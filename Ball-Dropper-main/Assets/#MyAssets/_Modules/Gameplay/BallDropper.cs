using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BallDropper : MonoBehaviour
{
    [Inject]
    Ball.Factory ballFactory;
    [Inject]
    GameplaySettings gameplaySettings;

    public void DropBall(BallSize ballSize)
    {
        var ball = ballFactory.Create(ballSize);
        ball.transform.SetParent(transform);
        var xOffset = Random.Range(-gameplaySettings.spawnXOffset, gameplaySettings.spawnXOffset);
        ball.transform.localPosition = new Vector3(xOffset, 0);
    }
}
