using Zenject;

public class GeneralInstaller : MonoInstaller
{
    public ScenesController scenesController;
    public GameplaySettings gameplaySettings;

    public AvailableTests availableTests;

    public override void InstallBindings()
    {
        BindFromInstance(scenesController);
        BindFromInstance(gameplaySettings);

        BindFromNew<CurTest>();
        BindFromInstance(availableTests);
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