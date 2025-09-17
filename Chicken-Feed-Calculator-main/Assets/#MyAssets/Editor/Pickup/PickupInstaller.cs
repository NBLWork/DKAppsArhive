using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class PickupInstaller : MyMonoInstaller
{
    [field: SerializeField]
    public string PickupTypesFolderName { get; } = "Pickup types";

    public override void InstallBindings()
    {
        var pickupTypes = Resources.LoadAll<PickupType>(PickupTypesFolderName);
        BindFromInstance(pickupTypes);
        Container.Bind<IFactory<PickupType, IPickup>>()
         .To<PickupFactory>()
         .AsSingle()
         .NonLazy();
    }
}
