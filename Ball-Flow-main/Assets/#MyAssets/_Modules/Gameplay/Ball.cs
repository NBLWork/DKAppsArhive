using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using Zenject;

public enum BallType
{
    Gray,
    Colorful
}

public class Ball : MonoBehaviour
{
    public ReactiveProperty<BallType> ballType = new();

    ReactiveCollection<Ball> ballsInTouch = new();

    SpriteRenderer sr;

    [Inject]
    GameplaySettings gameplaySettings;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        ballType.Subscribe(type =>
        {
            UpdateView();
        })
        .AddTo(this);

        ballsInTouch.ObserveAdd()
            .TakeWhile(_ => ballType.Value == BallType.Gray)
            .Select(_ => _.Value)
            .Where(otherBall => otherBall.ballType.Value == BallType.Colorful)
            .Subscribe(otherBall =>
            {
                ballType.Value = BallType.Colorful;
            })
            .AddTo(this);

        ballType
            .Where(type => type == BallType.Colorful)
            .Subscribe(type =>
        {
            ballsInTouch.Where(ball => ball.ballType.Value == BallType.Gray)
                .ForEach(ball => ball.ballType.Value = BallType.Colorful);
        })
        .AddTo(this);
    }

    void UpdateView()
    {
        if (ballType.Value == BallType.Colorful)
        {
            sr.sprite = RandomExtension.PickRandom(gameplaySettings.colorfulBallSprites);
        }
        else
        {
            sr.sprite = gameplaySettings.grayBallSprite;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            ballsInTouch.Add(collision.gameObject.GetComponent<Ball>());
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            ballsInTouch.Remove(collision.gameObject.GetComponent<Ball>());
        }
    }
}
