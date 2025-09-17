using System;
using System.Runtime.InteropServices;
using UniRx;
using UnityEngine;
using Zenject;

[CreateAssetMenu(menuName = "Scriptable Objects/" + nameof(RandomIntervalSpawnTriggerStrategy))]
public class RandomIntervalSpawnTriggerStrategy : SpawnTriggerStrategy
{
    [field: SerializeField]
    public MinMax Interval { get; private set; }

    public override IObservable<Unit> GetTriggerStream()
    {
        var repeated = Observable.Defer(() => Observable.Timer(TimeSpan.FromSeconds(Interval.Random())))
            .Select(_ => Unit.Default)
            .Repeat();

        return Observable.Return(Unit.Default)
            .Concat(repeated);
    }
}
