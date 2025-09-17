using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Zenject.CheatSheet;
using Zenject;

public enum BallSize
{
    Small,
    Medium,
    Large,
    ExtraLarge
}

public class Ball : MonoBehaviour
{
    public BallSize ballSize;

    public class Factory : PlaceholderFactory<BallSize, Ball>
    {
    }
}

public class BallFactory : IFactory<BallSize, Ball>
{
    [Inject]
    DiContainer container;
    [Inject]
    Ball ballPrefab;
    [Inject]
    GameplaySettings gameplaySettings;

    public Ball Create(BallSize ballSize)
    {
        var ball = container.InstantiatePrefabForComponent<Ball>(ballPrefab);
        ball.transform.localScale = Vector3.one * gameplaySettings.ballSizeScale[ballSize];
        ball.GetComponent<SpriteRenderer>().sprite = gameplaySettings.ballSizeSprites[ballSize];
        return ball;
    }
}
