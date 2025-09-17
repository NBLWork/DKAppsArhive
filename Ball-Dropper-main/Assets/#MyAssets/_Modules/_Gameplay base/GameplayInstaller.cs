using Cinemachine;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public BallDropper ballDropper;
    public Ball ballPrefab;
    public List<DropBallButton> dropBallButtons;
    public LevelLauncher levelLauncher;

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

        BindFromInstance(ballPrefab);
        BindFromInstance(ballDropper);
        Container.BindFactory<BallSize, Ball, Ball.Factory>().FromFactory<BallFactory>();
        BindFromInstance(dropBallButtons);
        var curDottedLine = levelLauncher.levels[currentLevel.level.Value - 1].GetComponentInChildren<DottedLine>(true);
        BindFromInstance(curDottedLine);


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