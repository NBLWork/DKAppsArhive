using UnityEngine;
using Zenject;

public class PickupFactory : IFactory<PickupType, IPickup>
{
    [Inject]
    DiContainer container;

    public IPickup Create(PickupType type)
    {
        return container.InstantiatePrefabForComponent<IPickup>(type.prefab);
    }
}
