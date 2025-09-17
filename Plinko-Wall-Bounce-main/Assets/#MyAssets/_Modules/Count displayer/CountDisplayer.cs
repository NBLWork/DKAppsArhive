using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

public class CountDisplayer : MonoBehaviour
{
    protected ITextSetter text;

    [Inject]
    protected ICount count;

    protected void Start()
    {
        text = GetComponentInChildren<ITextSetter>();

        count.AsObservable()
            .Subscribe(num =>
            {
                text.SetText(num.ToString());
            })
            .AddTo(this);
    }
}
