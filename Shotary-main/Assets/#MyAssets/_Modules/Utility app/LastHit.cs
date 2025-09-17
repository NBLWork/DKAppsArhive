using System;
using UniRx;
using UnityEngine;

public class LastHit : ICount
{
    readonly ReactiveProperty<int> _num = new ReactiveProperty<int>(0);
    public IReadOnlyReactiveProperty<int> Num => _num;

    public IObservable<int> AsObservable()
    {
        return _num.AsObservable();
    }

    public void SetLastHit(int num)
    {
        _num.Value = num;
    }
}
