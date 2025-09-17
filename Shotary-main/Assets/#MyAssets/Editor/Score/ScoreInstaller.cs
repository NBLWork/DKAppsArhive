using UnityEngine;
using Zenject;

public class ScoreInstaller : MyMonoInstaller
{
    public ScoreSettings scoreSettings;

    public override void InstallBindings()
    {
        BindFromNew<CurrentScore>();
        BindFromNew<BestScore>();
        Container.Bind<ICount>().To<CurrentScore>().FromResolve()
            .WhenInjectedInto<CurrentScoreUI>();
        Container.Bind<ICount>().To<BestScore>().FromResolve()
            .WhenInjectedInto<BestScoreUI>();

        BindFromInstance(scoreSettings);
    }
}