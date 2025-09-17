using UnityEngine;
using Zenject;

public class VisualEffectInstaller : MonoInstaller
{
    public BurstEffect burstEffectPrefab;

    public override void InstallBindings()
    {
        Container.BindMemoryPool<BurstEffect, BurstEffect.Pool>()
           .WithInitialSize(40)
           .FromComponentInNewPrefab(burstEffectPrefab)
           .UnderTransformGroup("Burst effects");
    }
}