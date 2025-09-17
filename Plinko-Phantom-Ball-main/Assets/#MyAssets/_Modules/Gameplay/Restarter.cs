using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class Restarter : IInitializable
{
    [Inject]
    Ball ball;
    [Inject]
    AreaToFit areaToFit;
    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    Disposer disposer;
    [Inject]
    GameEnder gameEnder;
    [Inject]
    CurrentScore score;

    public void Initialize()
    {
        ball.growthComplete
            .Where(complete => complete)
            .Subscribe(_ =>
            {
                GiveScoreIfGameNotOver();
                RestartAfterTime();
            })
            .AddTo(disposer.disposables);
    }

    void RestartAfterTime()
    {
        Observable.Timer(TimeSpan.FromSeconds(gameplaySettings.pauseBetweenBalls))
                        .Subscribe(_ => Restart())
                        .AddTo(disposer.disposables);
    }

    void GiveScoreIfGameNotOver()
    {
        Observable.NextFrame()
                        .Where(_ => !gameEnder.gameOver.Value)
                        .Subscribe(_ => score.curScore.Value += 1)
                        .AddTo(disposer.disposables);
    }

    public void Restart()
    {
        ball.ResetScaleAndGrowAbility();
        areaToFit.ResetFitArea();
    }
}
