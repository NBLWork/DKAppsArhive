using UnityEngine;
using Zenject;

public class GameplayInstaller : MyMonoInstaller
{
    [Header("General")]
    public ResultScreen resultScreen;
    public InputPanel inputPanel;
    public ScreenBorders screenBorders;

    public override void InstallBindings()
    {
        BindFromInstance(resultScreen);
        BindFromInstance(inputPanel);
        BindFromNew<GameEnder>();
        BindFromInstance(screenBorders);
        BindFromNew<Disposer>();

        
        Time.timeScale = 1f;
    }
}