using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class PassChecker : IInitializable
{
    public bool middleLine;
    public bool gates;

    [Inject]
    Disposer disposer;
    [Inject]
    Ball ball;
    [Inject]
    GameEnder gameEnder;

    public void Initialize()
    {
        Observable.EveryUpdate()
            .Subscribe(_ =>
            {
                if (middleLine && !gates)
                {
                    ball.JumpBack();

                    gameEnder.Win();
                }

                if (middleLine && gates)
                {
                    middleLine = false;
                    gates = false;
                }
            })
            .AddTo(disposer.disposables);
    }
}
