using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using AppsFlyerSDK;
using Castle.Core.Internal;
using Firebase.Analytics;
using Firebase.Messaging;
using UniRx;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Application = UnityEngine.Application;
using Screen = UnityEngine.Screen;
using ScreenOrientation = UnityEngine.ScreenOrientation;

#if UNITY_IOS
using Unity.Advertisement.IosSupport;
#endif

public class ExtraThinLoader : MonoBehaviour, IAppsFlyerConversionData
{
    [SerializeField] private ScreenOrientation setOrientation = ScreenOrientation.Portrait;
    [SerializeField] private List<GameObject> sleepingObjects;

    [SerializeField] private string endpoint;
    [SerializeField] private string host;
    [SerializeField] private string afSdkKey;
    [SerializeField] private string storeId;

    [SerializeField] private GameObject Loading;
    [SerializeField] private GameObject Background;
    [SerializeField] private GameObject RequestVertical;
    [SerializeField] private GameObject RequestHorizontal;
    [SerializeField] private GameObject NotReachable;

    private UniWebView _webView;
    private string _helpLink = "";
    private string _cookies = "";

    bool messageReceived = false;

    IDisposable rotationCancel;

    private bool ConversionBeenSent
    {
        get => PlayerPrefs.GetInt("ConversionBeenSent", 0) == 1;
        set
        {
            PlayerPrefs.SetInt("ConversionBeenSent", value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

#if UNITY_EDITOR
    string testAFID = "565356356356365-8886322";
#endif

    private void Awake()
    {
        Screen.orientation = ScreenOrientation.Portrait;
        UniWebView.SetAllowAutoPlay(true);
        UniWebView.SetAllowInlinePlay(true);
        UniWebView.SetEnableKeyboardAvoidance(true);
        UniWebView.SetJavaScriptEnabled(true);
        if (PushStatus == PushStatusState.Accepted)
            FirebaseMessaging.MessageReceived += OnMessageReceived;
        if (!SavedPushData.IsNullOrEmpty())
        {
            isFirebaseReuestLoad = true;
            _helpLink = SavedPushData;
            SavedPushData = null;
        }
    }

    private IEnumerator Start()
    {
        StartCoroutine(SpinLoading());
        if (_conversionStatus == ConversionStatus.Pending &&
            Application.internetReachability == NetworkReachability.NotReachable)
        {
            Screen.orientation = ScreenOrientation.Portrait;
            NotReachable.SetActive(true);
            Loading.SetActive(false);
            yield return new WaitWhile(() => true);
        }
#if UNITY_IOS
        if(ATTrackingStatusBinding.GetAuthorizationTrackingStatus() == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
            ATTrackingStatusBinding.RequestAuthorizationTracking();
#endif
        _webView = gameObject.AddComponent<UniWebView>();
        SetupWebview(_webView);
        yield return WaitForConversion(afSdkKey, storeId);
        StartCoroutine(SetUserAgentRoutine(_webView));
        var isConversionSent = false;
        //test/////
        //_webView.Load("https://benioosn.com/sTpWMd");
        //yield break;
        ///////////
        if (!isFirebaseReuestLoad) yield return SendConversion(b => { isConversionSent = b; });
        if ((_conversionStatus == ConversionStatus.Success || ConversionBeenSent) && !isFirebaseReuestLoad)
        {
            if (isConversionSent || ConversionBeenSent)
            {
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    Screen.orientation = ScreenOrientation.Portrait;
                    NotReachable.SetActive(true);
                    Loading.SetActive(false);
                    yield return new WaitWhile(() => true);
                }
                ConversionBeenSent = true;
                yield return LoadingPushWebview();

                Screen.orientation = ScreenOrientation.AutoRotation;
                if (!messageReceived)
                {
                    LogGAID();
                    _webView.Load(_helpLink);
                    Firebase.Analytics.FirebaseAnalytics.LogEvent("wv");
                }
            }
            else
                gameObject.SetActive(false);
        }
        else if (isFirebaseReuestLoad)
        {
            if (!messageReceived)
            {
                LogGAID();
                _webView.Load(_helpLink);
                Firebase.Analytics.FirebaseAnalytics.LogEvent("wv");
            }
        }
        else
            gameObject.SetActive(false);
    }

    private IEnumerator SpinLoading()
    {
        var rectTransform = Loading.transform.GetChild(0);
        while (true)
        {
            yield return new WaitForEndOfFrame();
            rectTransform.Rotate(0f, 0f, -300f * Time.deltaTime);
        }
    }

    private IEnumerator LoadingPushWebview(float cooldown = 2f)
    {
        _webView.Hide();
        yield return TryLoadPush();
        _webView.Show();
    }

    private IEnumerator SetUserAgentRoutine(UniWebView view)
    {
        yield return new WaitWhile(() => view == null);
        view.SetUserAgent("Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.6723.86 Mobile Safari/537.36");
    }


    private IEnumerator SendConversion(Action<bool> callback)
    {
#if !UNITY_EDITOR
        _conversionDictionary.TryAdd($"af_id",AppsFlyer.getAppsFlyerId());
#else
        _conversionDictionary.TryAdd("af_id", testAFID);
#endif
        _conversionDictionary.TryAdd("bundle_id", Application.identifier);
        _conversionDictionary.TryAdd("store_id", $"id{storeId}");
        _conversionDictionary.TryAdd("locale", CultureInfo.CurrentCulture.Name);
#if !UNITY_IOS
        _conversionDictionary.TryAdd("os", "Android");
#else
        _conversionDictionary.TryAdd("os", "iOS");
#endif
        if (!firebaseToken.IsNullOrEmpty()) _conversionDictionary.TryAdd("push_token", firebaseToken);
        if (!firebaseToken.IsNullOrEmpty()) _conversionDictionary.TryAdd("firebase_project_id", Firebase.FirebaseApp.DefaultInstance.Options.ProjectId);
        Debug.Log("FIREBASE PROJECT ID: " + Firebase.FirebaseApp.DefaultInstance.Options.ProjectId);

        var json = DictToJson(_conversionDictionary);
        bool haveResponse = false;
        var counter = 0;


        CookieJar.ClearAll();
        do
        {
            yield return new WaitForSeconds(.5f);
            counter++;
            var request = new UnityWebRequest($"{endpoint.TrimEnd('/')}/config.php", "POST")
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
                downloadHandler = new DownloadHandlerBuffer()
            };
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("User-Agent", "PostmanRuntime/7.41.2");
            request.SetRequestHeader("Accept", "*/*");
            //request.SetRequestHeader("Accept-Language", "en-US,en;q=0.9");
            request.SetRequestHeader("Connection", "keep-alive");
            if (!CookieJar.GetCookies().IsNullOrEmpty()) request.SetRequestHeader("Cookie", CookieJar.GetCookies());
            print(CookieJar.GetCookies());
            yield return request.SendWebRequest();

            foreach (var header in request.GetResponseHeaders().Where(header => header.Key == "Set-Cookie"))
            {
                CookieJar.Add(header.Value);
            }

            if (request.responseCode == 403)
            {
                print(request.downloadHandler.text);
                continue;
            }
            haveResponse = true;
            if (request.responseCode == 200 && AppsFlyer.CallbackStringToDictionary(request.downloadHandler.text).TryGetValue("ok", out var value))
            {
                //print(request.downloadHandler.text);
                _helpLink = (string)AppsFlyer.CallbackStringToDictionary(request.downloadHandler.text)["url"];
                callback?.Invoke(value is true);
            }
            else
            {
                //print(request.downloadHandler.text);
                callback?.Invoke(false);
            }
        } while (!haveResponse && counter < 10);
    }


    private void SendWebviewLaunchRequest()
    {
        if (PlayerPrefs.GetInt("FirstLaunchEvent", 0) == 0)
            AppsFlyer.sendEvent("webview_first_launch", new Dictionary<string, string>()
            {
                {AFInAppEvents.REVENUE, "1"}
            });
    }


    private void SetupWebview(UniWebView view)
    {
        view.EmbeddedToolbar.Hide();
        view.SetSupportMultipleWindows(true, true);
        view.SetAllowFileAccess(true);
        view.SetCalloutEnabled(true);
        view.SetBackButtonEnabled(true);
        view.SetAllowBackForwardNavigationGestures(true);
        view.SetAcceptThirdPartyCookies(true);
        view.RegisterOnRequestMediaCapturePermission(permission => UniWebViewMediaCapturePermissionDecision.Grant);

        view.OnShouldClose += webView => false;
        view.OnPageFinished += (webView, code, url) => OnLoadFinished(webView);

        view.AddUrlScheme("paytmmp");
        view.AddUrlScheme("phonepe");
        view.AddUrlScheme("bankid");
        view.OnMessageReceived += (v, message) => {
            var url = message.RawMessage;
            Application.OpenURL(url);
        };
        view.OnPageStarted += (webView, url) =>
        {
            Loading.SetActive(false);
            if (!url.StartsWith("https"))
                AppsFlyer.sendEvent("deeplink_load", new Dictionary<string, string>()
            {
                {"url", url}
            });
        };
        view.OnLoadingErrorReceived += (webView, code, message, payload) =>
        {
            Loading.SetActive(false);
            if (code is not (-1007 or -9 or 0)) return;
            if (payload.Extra != null &&
                payload.Extra.TryGetValue(UniWebViewNativeResultPayload.ExtraFailingURLKey, out var value))
                webView.Load((string)value);
        };
        view.OnOrientationChanged += (webView, orientation) =>
        {
            rotationCancel?.Dispose();

            rotationCancel = Observable.Timer(TimeSpan.FromSeconds(0.33))
                .Subscribe(_ =>
                {
                    webView.Frame = FlipRectY(Screen.safeArea);
                })
                .AddTo(this);
        };
        view.OnMultipleWindowOpened += (webView, id) =>
        {
            rotationCancel?.Dispose();

            rotationCancel = Observable.Timer(TimeSpan.FromSeconds(0.33))
                .Subscribe(_ =>
                {
                    webView.Frame = FlipRectY(Screen.safeArea);
                })
                .AddTo(this);

            webView.ScrollTo(0, 0, false);
        };
    }

    private void OnLoadFinished(UniWebView view)
    {
        IEnumerator Show()
        {
            Loading.SetActive(false);
            yield return new WaitForEndOfFrame();
            yield return new WaitWhile(() => Loading.activeSelf);
            view.Show();
            yield return new WaitForEndOfFrame();
            view.Frame = FlipRectY(Screen.safeArea);
        }
        StartCoroutine(Show());
        isFirebaseReuestLoad = false;
        SavedPushData = null;
    }

    private void OnDisable()
    {
        Screen.orientation = setOrientation;
        sleepingObjects.ForEach(x => x.SetActive(true));
    }

    private string DictToJson(Dictionary<string, object> dictionary) =>

        "{" + string.Join(",", dictionary.Select(kvp => kvp.Value != null ?
            $"\"{kvp.Key}\":{(kvp.Value is string ? $"\"{kvp.Value}\"" : kvp.Value.ToString().ToLower())}" : $"\"{kvp.Key}\":null")) + "}";

    private static Rect FlipRectY(Rect rect) => new(rect.x, Screen.height - rect.yMax, rect.width, rect.height);


    //Firebase stuff

    private string firebaseToken = null;
    private bool isFirebaseReuestLoad = false;


    private string SavedPushData
    {
        get => PlayerPrefs.GetString("SavedPushData", null);
        set
        {
            PlayerPrefs.SetString("SavedPushData", value);
            PlayerPrefs.Save();
        }
    }

    private DateTime LastRequestDate
    {
        get => DateTime.FromBinary(long.Parse(PlayerPrefs.GetString("LastRequestDate", "0")));
        set
        {
            PlayerPrefs.SetString("LastRequestDate", value.ToBinary().ToString());
            PlayerPrefs.Save();
        }
    }

    private enum PushStatusState
    {
        Declined,
        Accepted,
        Unasked
    }

    private PushStatusState PushStatus
    {
        get => (PushStatusState)PlayerPrefs.GetInt("pushStatus", (int)PushStatusState.Unasked);
        set
        {
            PlayerPrefs.SetInt("pushStatus", (int)value);
            PlayerPrefs.Save();
        }
    }

    private IEnumerator TryLoadPush(float timeout = 10f)
    {
        if ((DateTime.UtcNow - LastRequestDate > TimeSpan.FromDays(3) && PushStatus == PushStatusState.Declined) ||
            PushStatus == PushStatusState.Unasked)
        {
            LastRequestDate = DateTime.UtcNow;
            yield return AskForPush();
        }
        if (PushStatus == PushStatusState.Accepted)
        {
            yield return FirebaseMessaging.RequestPermissionAsync();
#if UNITY_EDITOR
            OnTokenReceived(this, new TokenReceivedEventArgs("testToken"));
#else
            FirebaseMessaging.TokenReceived += OnTokenReceived;
            FirebaseMessaging.MessageReceived += OnMessageReceived;
#endif
            var timestamp = Time.time;
            yield return new WaitWhile(() => firebaseToken.IsNullOrEmpty() && Time.time - timestamp < timeout);
        }
    }


    private void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        firebaseToken = token.Token;
        IEnumerator WaitAndSend()
        {
            yield return new WaitForSeconds(3f);
            StartCoroutine(SendConversion(null));
        }
        StartCoroutine(WaitAndSend());
    }

    private void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        var data = e.Message.Data;
        if (!data.TryGetValue("url", out var url)) return;
        if (e.Message.NotificationOpened) SavedPushData = url;
        isFirebaseReuestLoad = true;

        if (_webView != null) Destroy(_webView);
        _webView = gameObject.AddComponent<UniWebView>();
        SetupWebview(_webView);
        LogGAID();
        _webView.Load(url);
        _webView.Show();
        messageReceived = true;
        Firebase.Analytics.FirebaseAnalytics.LogEvent("wv");
    }


    private IEnumerator AskForPush()
    {
        LinkButtons(RequestVertical);
        LinkButtons(RequestHorizontal);
        var isWaiting = true;

        Screen.orientation = ScreenOrientation.AutoRotation;
        if (Screen.orientation == ScreenOrientation.Portrait)
            RequestVertical.SetActive(true);
        else
            RequestHorizontal.SetActive(true);

        var orientationChangeRoutine = StartCoroutine(WaitForOrientationChange());

        yield return new WaitWhile(() => isWaiting);
        StopCoroutine(orientationChangeRoutine);
        RequestVertical.SetActive(false);
        RequestHorizontal.SetActive(false);
        Loading.SetActive(false);
        yield break;

        void LinkButtons(GameObject request)
        {
            var buttons = request.GetComponentsInChildren<UnityEngine.UI.Button>();
            var acceptButton = buttons.Find(x => x.name == "Accept");
            var declineButton = buttons.Find(x => x.name == "Decline");
            acceptButton.onClick.AddListener(() =>
            {

                if (getSDKInt() >= 33 && !UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
                    UnityEngine.Android.Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");

                PushStatus = PushStatusState.Accepted;
                acceptButton.onClick.RemoveAllListeners();
                isWaiting = false;
            });
            declineButton.onClick.AddListener(() =>
            {
                PushStatus = PushStatusState.Declined;
                declineButton.onClick.RemoveAllListeners();
                isWaiting = false;
            });
        }


        static int getSDKInt()
        {
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<int>("SDK_INT");
            }
        }

        IEnumerator WaitForOrientationChange()
        {
            while (true)
            {
                switch (Screen.orientation)
                {
                    case ScreenOrientation.Portrait:
                        RequestVertical.SetActive(true);
                        RequestHorizontal.SetActive(false);
                        break;
                    case ScreenOrientation.LandscapeLeft:
                    case ScreenOrientation.LandscapeRight:
                        RequestVertical.SetActive(false);
                        RequestHorizontal.SetActive(true);
                        break;
                }

                yield return new WaitForEndOfFrame();
            }
        }
    }


    //Appsflyer stuff

    private enum ConversionStatus
    {
        Pending,
        Success,
        Fail
    }

    private string SavedConversion
    {
        get => PlayerPrefs.GetString("SavedConversion", "");
        set
        {
            PlayerPrefs.SetString("SavedConversion", value);
            PlayerPrefs.Save();
        }
    }

    private ConversionStatus _conversionStatus = ConversionStatus.Pending;
    private Dictionary<string, object> _conversionDictionary = new Dictionary<string, object>();

    private IEnumerator WaitForConversion(string sdkKey, string appId, float timeout = 10f)
    {
        if (!SavedConversion.IsNullOrEmpty())
        {
            _conversionDictionary = AppsFlyer.CallbackStringToDictionary(SavedConversion);
            _conversionStatus = ConversionStatus.Success;
        }
        AppsFlyer.initSDK(sdkKey, "", this);
        AppsFlyer.startSDK();
#if UNITY_EDITOR
        _conversionStatus = ConversionStatus.Success;
        _conversionDictionary = AppsFlyer.CallbackStringToDictionary("{\"adset\": \"s1s3\", \"af_adset\": \"mm3\", \"adgroup\": \"s1s3\", \"campaign_id\": \"6068535534218\", \"af_status\": \"Non-organic\", \"agency\": \"Test\", \"af_sub3\": null, \"af_siteid\": null, \"adset_id\": \"6073532011618\", \"is_fb\": true, \"is_first_launch\": true, \"click_time\": \"2017-07-18 12:55:05\", \"iscache\": false, \"ad_id\": \"6074245540018\", \"af_sub1\": \"439223\",\"campaign\": \"Comp_22_GRTRMiOS_111123212_US_iOS_GSLTS_wafb unlim access\",\"is_paid\": true,\"af_sub4\": \"01\",\"adgroup_id\": \"6073532011418\",\"is_mobile_data_terms_signed\": true,\"af_channel\": \"Facebook\",\"af_sub5\": null,\"media_source\": \"Facebook Ads\",\"install_time\": \"2017-07-19 08:06:56.189\",\"af_sub2\": null}");
#endif
        var timestamp = Time.time;
        yield return new WaitWhile(() => _conversionStatus == ConversionStatus.Pending && Time.time - timestamp < timeout);
    }

    public void onConversionDataSuccess(string conversionData)
    {
        if (_conversionStatus == ConversionStatus.Success) return;
        SavedConversion = conversionData;
        _conversionStatus = ConversionStatus.Success;
        _conversionDictionary = AppsFlyer.CallbackStringToDictionary(conversionData);
    }

    public void onConversionDataFail(string error) => _conversionStatus = ConversionStatus.Fail;
    public void onAppOpenAttribution(string attributionData) => throw new NotImplementedException();
    public void onAppOpenAttributionFailure(string error) => throw new NotImplementedException();


    public static void GetAdvertisingID(Action<string> callback)
    {
        string advertisingID = "";
        try
        {
            AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = up.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaClass client = new AndroidJavaClass("com.google.android.gms.ads.identifier.AdvertisingIdClient");
            AndroidJavaObject adInfo = client.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", currentActivity);

            advertisingID = adInfo.Call<string>("getId").ToString();
        }
        catch (Exception exc)
        {
            Debug.Log("Can't get GAID: " + exc.Message);
        }
        callback?.Invoke(advertisingID);
    }

    public void LogGAID()
    {
        GetAdvertisingID((advertisingId) =>
        {
            Debug.Log("Google Advertising ID: " + advertisingId);
            FirebaseAnalytics.LogEvent("adid", new Parameter("gaid", advertisingId));
        });
    }
}



public static class CookieJar
{
    private static Dictionary<string, string> _cookies = new Dictionary<string, string>();

    public static void ClearAll()
    {
        _cookies = new Dictionary<string, string>();
    }

    public static void Add(string cookie)
    {
        var cookieString = cookie.Split(';')[0];
        if (_cookies.ContainsKey(cookieString.Split('=')[0]))
            _cookies[cookieString.Split('=')[0]] = cookieString.Split('=')[1];
        else
            _cookies.Add(cookieString.Split('=')[0], cookieString.Split('=')[1]);
    }


    public static string GetCookies()
    {
        if (_cookies.Count == 0) return "";
        StringBuilder sb = new StringBuilder();
        foreach (var item in _cookies)
        {
            sb.Append(item.Key).Append('=').Append(item.Value).Append(";");
        }
        return sb.ToString().TrimEnd(';');
    }
}