using UnityEngine;
using Zenject;
using UniRx;
using System;

public class Spawner<Param, Value> : IInitializable where Param : ScriptableObject
{
    [Inject]
    SpawnerConfig spawnerConfig;
    [Inject]
    Disposer disposer;
    [Inject]
    IFactory<Param, Value> factory;

    public void Initialize()
    {
        spawnerConfig.TriggerStrategy.GetTriggerStream()
            .Subscribe(_ => SpawnItem())
            .AddTo(disposer.disposables);
    }

    void SpawnItem()
    {
        var type = spawnerConfig.ItemStrategy.GetItemType();

        if (type is not Param itemType)
        {
            Debug.LogError("Wrong type");
            return;
        }

        var item = factory.Create(itemType);

        var itemGO = (item as Component)?.gameObject;

        itemGO.transform.SetParent(spawnerConfig.SpawnRoot.transform);

        var position = spawnerConfig.PositionStrategy.GetPosition();

        if (spawnerConfig.PositionStrategy.UseLocalPosition)
        {
            itemGO.transform.localPosition = position;
        }
        else
        {
            itemGO.transform.position = position;
        }
    }
}
