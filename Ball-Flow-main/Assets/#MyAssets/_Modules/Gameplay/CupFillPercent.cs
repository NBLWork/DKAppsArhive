using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class CupFillPercent : ICount, IInitializable
{
    public ReactiveProperty<float> fillPercent = new();

    [Inject]
    Cup cup;
    [Inject]
    List<Ball> levelBalls;
    [Inject]
    Disposer disposer;

    public void Initialize()
    {
        cup.balls.ObserveCountChanged()
            .Subscribe(count =>
            {
                fillPercent.Value = ((float)count) / ((float)levelBalls.Count) * 100;
            })
            .AddTo(disposer.disposables);
    }

    public IObservable<int> AsObservable()
    {
        return fillPercent.Select(percent => (int)percent);
    }
}
