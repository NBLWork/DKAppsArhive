using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ChangeSceneButton : MonoBehaviour
{
    [SerializeField]
    string sceneName;

    void Start()
    {
        GetComponent<Button>().OnClickAsObservable()
            .Subscribe(_ =>
            {
                SceneManager.LoadScene(sceneName);
            })
            .AddTo(this);
    }
}
