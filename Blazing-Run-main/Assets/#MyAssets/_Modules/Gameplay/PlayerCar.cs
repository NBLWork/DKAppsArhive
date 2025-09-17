using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class PlayerCar : MonoBehaviour
{
    public Rigidbody2D rb;

    [Inject]
    ChangingFloat speed;
    [Inject]
    GameplaySettings gameplaySettings;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Observable.EveryFixedUpdate().
            Subscribe(_ =>
            {
                rb.velocity = new Vector2(rb.velocity.x, speed.CurrentValue);
            })
            .AddTo(this);
    }
}
