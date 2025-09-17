using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

public class YouAreRaising : MonoBehaviour
{
    [Inject]
    InputRestrictions inputRestrictions;

    void Start()
    {
        inputRestrictions.Value.Subscribe(value =>
        {
            GetComponent<TMP_Text>().text = $"You are raising {value} Birds";
        })
        .AddTo(this);
    }
}
