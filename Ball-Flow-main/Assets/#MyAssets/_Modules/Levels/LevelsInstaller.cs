using Zenject;

public class LevelsInstaller : MonoInstaller
{
    public LevelsSettings levelsSettings;

    public override void InstallBindings()
    {
        BindFromInstance(levelsSettings);
        BindFromNew<LevelsCompletion>();
        BindFromNew<LevelsGrades>();
        BindFromNew<CurrentLevel>();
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