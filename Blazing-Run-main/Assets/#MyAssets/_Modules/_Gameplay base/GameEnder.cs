using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using Zenject;

public class GameEnder : IInitializable
{
    public ReactiveProperty<bool> gameOver = new();

    [Inject]
    ResultScreen resultScreen;
    [Inject]
    ScenesController scenesController;
    [Inject]
    Disposer disposer;
    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    ScreenBordersCollider screenBordersCollider;

    public void Initialize()
    {

    }

    public void Win()
    {
        if (!gameOver.Value)
        {
            gameOver.Value = true;

            resultScreen.Show();
        }
    }

    public void Lose()
    {
        if (!gameOver.Value)
        {
            gameOver.Value = true;

            Observable.Timer(TimeSpan.FromSeconds(gameplaySettings.loseReloadDelay))
                .Subscribe(_ =>
                {
                    scenesController.LoadScene(Scenes.Gameplay);
                })
                .AddTo(disposer.disposables);
        }
    }
}
