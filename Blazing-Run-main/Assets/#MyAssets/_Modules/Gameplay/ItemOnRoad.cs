using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public enum ItemOnRoadNames
{
    Petrol,
    Clif,
    Oil
}

public class ItemOnRoad : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 10);
    }

    public class Factory : PlaceholderFactory<ItemOnRoadNames, ItemOnRoad>
    {
    }
}

public class ItemOnRoadFactory : IFactory<ItemOnRoadNames, ItemOnRoad>
{
    [Inject]
    DiContainer container;
    [Inject]
    Petrol petrolPrefab;
    [Inject]
    Clif clifPrefab;
    [Inject]
    Oil oilPrefab;

    public ItemOnRoad Create(ItemOnRoadNames name)
    {
        return name switch
        {
            ItemOnRoadNames.Petrol => container.InstantiatePrefabForComponent<ItemOnRoad>(petrolPrefab),
            ItemOnRoadNames.Clif => container.InstantiatePrefabForComponent<ItemOnRoad>(clifPrefab),
            ItemOnRoadNames.Oil => container.InstantiatePrefabForComponent<ItemOnRoad>(oilPrefab),
            _ => null
        };
    }
}
