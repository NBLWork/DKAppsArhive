using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class Cup : MonoBehaviour
{
    public ReactiveCollection<Ball> balls = new();

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    GameEnder gameEnder;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Ball"))
        {
            return;
        }

        var ball = collision.GetComponent<Ball>();

        if (ball.ballType.Value == BallType.Colorful)
        {
            balls.Add(ball);

            if (balls.Count >= gameplaySettings.maxBallsInCupBeforeHideThem)
            {
                ball.gameObject.SetActive(false);
            }
        }
        else
        {
            ball.gameObject.SetActive(false);
            gameEnder.Lose();
        }
    }
}
