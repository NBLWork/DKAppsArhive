using Cinemachine;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public Ball ball;
    public PointsToMoveBetween pointsToMoveBetween;
    public AreaToFit areaToFit;

    [Header("General")]
    public ResultScreen resultScreen;
    public InputPanel inputPanel;
    public ScreenBorders screenBorders;


    public override void InstallBindings()
    {
        BindFromNew<Disposer>();
        BindFromInstance(resultScreen);
        BindFromInstance(inputPanel);
        BindFromNew<GameEnder>();
        BindFromInstance(screenBorders);
        BindScore();

        BindFromInstance(pointsToMoveBetween);
        BindFromInstance(ball);
        BindFromInstance(areaToFit);
        BindFromNew<Restarter>();

        Time.timeScale = 3f;
    }

    void BindScore()
    {
        BindFromNew<CurrentScore>();
        BindFromNew<BestScore>();
        Container.Bind<ICount>().To<CurrentScore>().FromResolve()
            .WhenInjectedInto<CurrentScoreUI>();
        Container.Bind<ICount>().To<BestScore>().FromResolve()
            .WhenInjectedInto<BestScoreUI>();
    }

    IfNotBoundBinder BindFromNew<T>()
    {
        return Container.BindInterfacesAndSelfTo<T>().FromNew().AsSingle().NonLazy();
    }

    ScopeConcreteIdArgConditionCopyNonLazyBinder BindFromInstance<T>(T instance)
    {
        return Container.BindInterfacesAndSelfTo<T>().FromInstance(instance);
    }
}