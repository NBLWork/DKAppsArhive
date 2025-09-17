using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class PurchaseHintButton : MonoBehaviour
{
    public Hint hint;

    [Inject]
    public Currency currency;

    void Start()
    {
        currency.Num.Subscribe(num =>
            {
                if (num >= 5)
                {
                    GetComponent<Button>().interactable = true;
                }
                else
                {
                    GetComponent<Button>().interactable = false;
                }
            })
            .AddTo(this);

        GetComponent<Button>().OnClickAsObservable()
            .Subscribe(_ =>
            {
                currency.Num.Value -= 5;
                hint.ShowRandomHint();
            })
            .AddTo(this);
    }
}
