using Cinemachine;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public LevelLauncher levelLauncher;
    public Cup cup;

    [Inject]
    CurrentLevel currentLevel;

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
        //BindScore();


        var curLevelBalls = levelLauncher.levels[currentLevel.level.Value - 1].GetComponentsInChildren<Ball>(true).ToList();
        BindFromInstance(curLevelBalls);
        BindFromInstance(cup);

        BindFromNew<CupFillPercent>();
        Container.Bind<ICount>().To<CupFillPercent>().FromResolve()
            .WhenInjectedInto<CupFillPercentUI>();


        Time.timeScale = 1f;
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