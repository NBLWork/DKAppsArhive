using System;
using UniRx;
using UnityEngine;

public class ArrowsFired : ICount
{
    readonly ReactiveProperty<int> _num = new ReactiveProperty<int>(0);
    public IReadOnlyReactiveProperty<int> Num => _num;

    public IObservable<int> AsObservable()
    {
        return _num.AsObservable();
    }

    public void AddArrowFired()
    {
        _num.Value += 1;
    }
}
