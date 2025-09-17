using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class UtilityAppInstaller : MyMonoInstaller
{
    public override void InstallBindings()
    {
        BindFromNew<ArrowsFired>();
        BindFromNew<LastHit>();
        BindFromNew<Score>();

        Container.Bind<ICount>()
            .To<Score>()
            .FromResolve()
            .WhenInjectedInto<ScoreUI>();

        Container.Bind<ICount>()
            .To<LastHit>()
            .FromResolve()
            .WhenInjectedInto<LastHitUI>();

        Container.Bind<ICount>()
            .To<ArrowsFired>()
            .FromResolve()
            .WhenInjectedInto<ArrowsFiredUI>();
    }
}