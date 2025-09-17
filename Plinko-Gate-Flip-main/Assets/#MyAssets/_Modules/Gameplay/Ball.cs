using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class Ball : MonoBehaviour
{
    Rigidbody2D rb;

    bool block;
    ReactiveProperty<float> lastPos = new();

    Tween jumpAnimation;

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    InputPanel inputPanel;
    [Inject]
    CurrentScore currentScore;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.velocity = Vector3.up * gameplaySettings.ballSpeed;

        inputPanel.pointerDown
            .Where(_ => !block)
            .Subscribe(_ =>
        {
            block = true;
            lastPos.Value = transform.position.x;

            jumpAnimation = transform.DOMoveX(-lastPos.Value, gameplaySettings.leftRightMoveDuration)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    block = false;
                    lastPos.Value *= -1;
                });
        })
        .AddTo(this);

        lastPos
            .Skip(2)
            .Subscribe(_ =>
        {
            currentScore.curScore.Value++;
        })
            .AddTo(this);
    }

    public void JumpBack()
    {
        jumpAnimation.Kill();
        jumpAnimation = rb.DOMoveX(lastPos.Value, gameplaySettings.leftRightMoveDuration)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    block = false;
                });
    }
}
