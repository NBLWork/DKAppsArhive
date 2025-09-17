using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public Player player;
    public Ball ballPrefab;
    public Bomb bombPrefab;
    public Soda sodaPrefab;

    [Header("General")]
    public ScreenBordersCollider screenBordersCollider;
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
        BindFromInstance(screenBordersCollider);

        BindFromInstance(player);
        BindFromNew<JumpSystem>();

        Container.BindFactory<Ball, Ball.Factory>().FromComponentInNewPrefab(ballPrefab);
        Container.BindFactory<Bomb, Bomb.Factory>().FromComponentInNewPrefab(bombPrefab);
        Container.BindFactory<Soda, Soda.Factory>().FromComponentInNewPrefab(sodaPrefab);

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