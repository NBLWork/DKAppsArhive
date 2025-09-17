using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class Ball : MonoBehaviour
{
    [HideInInspector]
    public Rigidbody2D rb;
    int sign;

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    InputPanel inputPanel;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sign = RandomExtension.RandomSign();

        LaunchBall();
        SubscribeToDirectionChange();
        AddLeftRightVelocityOverTime();
    }

    void AddLeftRightVelocityOverTime()
    {
        Observable.EveryFixedUpdate()
                    .Subscribe(_ =>
                    {
                        rb.velocity += new Vector2(sign * gameplaySettings.rightLeftAcceleration, 0);
                    })
                    .AddTo(this);
    }

    void SubscribeToDirectionChange()
    {
        inputPanel.pointerDown
                    .Subscribe(_ => 
                    {
                        sign = -sign;
                    })
                    .AddTo(this);
    }

    void LaunchBall()
    {
        rb.velocity = new Vector2(0, -gameplaySettings.forwardSpeed);
    }
}
