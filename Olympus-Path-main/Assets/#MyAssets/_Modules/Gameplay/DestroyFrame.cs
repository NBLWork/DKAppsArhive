using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class DestroyFrame : MonoBehaviour
{
    Rigidbody2D rb;

    [Inject]
    Ball ball;
    [Inject]
    GameEnder gameEnder;
    [Inject]
    Obstacle.Pool obstaclePool;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Observable.EveryFixedUpdate()
            .Subscribe(_ =>
            {
                rb.MovePosition(new Vector2(rb.position.x, ball.rb.position.y));
            })
            .AddTo(this);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameEnder.EndGame();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            obstaclePool.Despawn(collision.gameObject.GetComponent<Obstacle>());
        }
    }
}
