using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public Petrol petrolPrefab;
    public Clif clifPrefab;
    public Oil oilPrefab;
    public PlayerCar playerCar;
    public List<Wall> walls;

    [Header("General")]
    public ScreenBordersCollider screenBordersCollider;
    public ResultScreen resultScreen;
    public InputPanel inputPanel;
    public ScreenBorders screenBorders;


    [Inject]
    GameplaySettings gameplaySettings;

    public override void InstallBindings()
    {
        BindFromNew<Disposer>();
        BindFromInstance(resultScreen);
        BindFromInstance(inputPanel);
        BindFromNew<GameEnder>();
        BindFromInstance(screenBorders);
        BindScore();
        BindFromInstance(screenBordersCollider);

        BindFromInstance(petrolPrefab);
        BindFromInstance(clifPrefab);
        BindFromInstance(oilPrefab);
        Container.BindFactory<ItemOnRoadNames, ItemOnRoad, ItemOnRoad.Factory>().FromFactory<ItemOnRoadFactory>();
        BindFromInstance(playerCar);
        BindFromInstance(walls);

        var speed = new ChangingFloat(gameplaySettings.playerCarSpeed);
        Container.QueueForInject(speed);
        Container.BindInterfacesAndSelfTo<ChangingFloat>().FromInstance(speed)
            .WhenInjectedInto<PlayerCar>();

        var generationInterval = new ChangingFloat(gameplaySettings.generationInterval);
        Container.QueueForInject(generationInterval);
        Container.BindInterfacesAndSelfTo<ChangingFloat>().FromInstance(generationInterval)
            .WhenInjectedInto<ItemOnRoadGenerator>();

        Time.timeScale = 1;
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

    void BindFromNew<T>()
    {
        Container.BindInterfacesAndSelfTo<T>().FromNew().AsSingle().NonLazy();
    }

    void BindFromInstance<T>(T instance)
    {
        Container.BindInterfacesAndSelfTo<T>().FromInstance(instance);
    }
}