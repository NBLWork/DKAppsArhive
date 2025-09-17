using System;
using UniRx;
using UnityEngine;

public class Score : ICount
{
    readonly ReactiveProperty<int> _num = new ReactiveProperty<int>(0);
    public IReadOnlyReactiveProperty<int> Num => _num;

    public IObservable<int> AsObservable()
    {
        return _num.AsObservable();
    }

    public void AddScore(int num)
    {
        _num.Value += num;
    }
}
