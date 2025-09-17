using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;


public class TutorialWindow : MonoBehaviour
{
    bool wasShown
    {
        get => PlayerPrefsExtension.GetBool(nameof(TutorialWindow), false);
        set => PlayerPrefsExtension.SetBool(nameof(TutorialWindow), value);
    }

    void Start()
    {
        gameObject.SetActive(!wasShown);

        GetComponent<Button>().OnClickAsObservable()
            .Subscribe(_ =>
            {
                wasShown = true;
                gameObject.SetActive(false);
            })
            .AddTo(this);
    }
}
