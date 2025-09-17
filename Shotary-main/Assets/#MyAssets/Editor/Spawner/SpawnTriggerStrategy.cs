using System;
using UniRx;
using UnityEngine;

public abstract class SpawnTriggerStrategy : ScriptableObject
{
    public abstract IObservable<Unit> GetTriggerStream();
}
