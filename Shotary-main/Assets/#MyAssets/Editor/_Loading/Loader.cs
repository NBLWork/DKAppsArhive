using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class Loader : MonoBehaviour
{
    [Inject]
    ScenesController scenesController;

    void Start()
    {
        gameObject.ObserveEveryValueChanged(gameObject => gameObject.activeSelf)
            .Where(active => !active)
            .Subscribe(_ =>
            {
                print("loader is not active!");
                scenesController.LoadScene(Scenes.MainMenu);
            })
            .AddTo(this);
    }
}
