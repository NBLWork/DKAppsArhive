using UnityEngine;
using Zenject;

public class GeneralInstaller : MyMonoInstaller
{
    [Header("General")]
    public ScenesController scenesController;
    public GameplaySettings gameplaySettings;

    public override void InstallBindings()
    {
        BindFromInstance(scenesController);
        BindFromInstance(gameplaySettings);
    }
}