using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SetTestOnClick : MonoBehaviour
{
    public TestData test;

    [Inject]
    CurTest curTest;

    void Start()
    {
        GetComponent<Button>().OnClickAsObservable()
            .Subscribe(_ =>
            {
                curTest.curTest = test;
            })
            .AddTo(this);
    }
}
