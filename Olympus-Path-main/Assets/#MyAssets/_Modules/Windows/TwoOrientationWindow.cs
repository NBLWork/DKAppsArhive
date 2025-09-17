using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class TwoOrientationWindow : MonoBehaviour, IWindow
{
    public Window portraitWindow;
    public Window landscapeWindow;

    void Start()
    {
        Observable.EveryUpdate()
            .Where(_ => gameObject.activeInHierarchy)
            .Select(_ => Screen.orientation)
            .DistinctUntilChanged()
            .Subscribe(_ =>
            {
                ShowWindowAccordingToOrientation();
            })
            .AddTo(this);
    }

    public void Show()
    {
        ShowWindowAccordingToOrientation();

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void ShowWindowAccordingToOrientation()
    {
        if (Screen.orientation == ScreenOrientation.Portrait)
        {
            portraitWindow.Show();
            landscapeWindow.Hide();
        }
        else
        {
            landscapeWindow.Show();
            portraitWindow.Hide();
        }
    }
}
