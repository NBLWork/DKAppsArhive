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
    List<DropBallButton> dropBallButtons;
    [Inject]
    DottedLine dottedLine;
    [Inject]
    LevelsCompletion levelsCompletion;
    [Inject]
    CurrentLevel currentLevel;

    public void Initialize()
    {
        Observable.EveryUpdate()
            .Where(_ =>
            {
                return dropBallButtons.TrueForAll(button => button.curNumOfBalls.Value == 0);
            })
            .Delay(TimeSpan.FromSeconds(gameplaySettings.delayBeforeWinCheck))
            .Where(_ =>
            {
                return dottedLine.ballsTouchingLine.Count == 0;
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
