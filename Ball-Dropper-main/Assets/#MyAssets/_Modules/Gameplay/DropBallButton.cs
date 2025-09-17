using System.Collections;
using System.Collections.Generic;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using Zenject;
using System;
using TMPro;

public class DropBallButton : MonoBehaviour
{
    public BallSize ballSize;

    public ReactiveProperty<int> curNumOfBalls = new();

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    BallDropper ballDropper;
    [Inject]
    CurrentLevel currentLevel;

    void Start()
    {
        var button = GetComponent<Button>();

        button.OnPointerDownAsObservable()
            .Do(_ => DropBall())
            .SelectMany(_ => Observable.Interval(TimeSpan.FromSeconds(gameplaySettings.ballDropInterval[ballSize])))
            .TakeUntil(button.OnPointerUpAsObservable())
            .RepeatUntilDestroy(this)
            .Subscribe(_ =>
            {
                DropBall();
            })
            .AddTo(this);

        curNumOfBalls.Value = gameplaySettings.numberOfBallsOnLevel[currentLevel.level.Value][ballSize];

        var text = GetComponentInChildren<TMP_Text>();

        curNumOfBalls.Subscribe(_ =>
        {
            text.text = curNumOfBalls.ToString();
        })
        .AddTo(this);
    }

    private void DropBall()
    {
        if (curNumOfBalls.Value > 0)
        {
            ballDropper.DropBall(ballSize);
            curNumOfBalls.Value--;
        }
    }
}
