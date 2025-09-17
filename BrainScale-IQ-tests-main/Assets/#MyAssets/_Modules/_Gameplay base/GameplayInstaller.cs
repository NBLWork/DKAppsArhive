using Cinemachine;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    public ResultScreen resultScreen;
    public ScreenBorders screenBorders;

    public QuestionUI questionUI;

    [Inject]
    CurTest curTest;
    [Inject]
    AvailableTests availableTests;

    public override void InstallBindings()
    {
        BindFromNew<Disposer>();
        BindFromInstance(resultScreen);
        BindFromNew<GameEnder>();

        BindFromNew<Score>();
        BindFromInstance(screenBorders);

        BindFromInstance(questionUI);
        BindFromNew<TestingProcess>();

        if (curTest.curTest == null)
        {
            curTest.curTest = availableTests.tests[0];
        }

        Time.timeScale = 1;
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