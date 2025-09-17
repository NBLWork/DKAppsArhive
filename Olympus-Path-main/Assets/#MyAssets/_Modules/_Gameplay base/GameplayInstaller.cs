using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public ResultScreen resultScreen;
    public InputPanel inputPanel;
    public Ball ball;
    public Obstacle obstaclePrefab;

    public override void InstallBindings()
    {
        BindFromNew<Disposer>();
        BindFromInstance(resultScreen);
        BindFromInstance(inputPanel);
        BindFromNew<GameEnder>();

        BindFromNew<Score>();
        BindFromInstance(ball);

        Time.timeScale = 1;

        Container.BindMemoryPool<Obstacle, Obstacle.Pool>()
            .WithInitialSize(40)
            .FromComponentInNewPrefab(obstaclePrefab)
            .UnderTransformGroup("Obstacles");
    }

    void BindFromNew<T>()
    {
        Container.BindInterfacesAndSelfTo<T>().FromNew().AsSingle().NonLazy();
    }

    void BindFromInstance<T>(T instance)
    {
        Container.BindInterfacesAndSelfTo<T>().FromInstance(instance);
    }
}