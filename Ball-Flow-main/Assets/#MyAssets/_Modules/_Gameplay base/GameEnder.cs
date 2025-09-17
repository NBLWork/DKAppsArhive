using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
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
    LevelsCompletion levelsCompletion;
    [Inject]
    CurrentLevel currentLevel;
    [Inject]
    List<Ball> levelBalls;
    [Inject]
    Cup cup;

    public void Initialize()
    {
        cup.balls.ObserveCountChanged()
            .Where(count =>
            {
                return count == levelBalls.Count;
            })
            .Subscribe(_ =>
            {
                Win();
            })
            .AddTo(disposer.disposables);
    }

    public void Win()
    {
        if (!gameOver.Value)
        {
            gameOver.Value = true;

            levelsCompletion[currentLevel.level.Value] = true;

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
