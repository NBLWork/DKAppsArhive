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
    float lastPos;

    public bool touchesGates;

    Tween jumpAnimation;

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    InputPanel inputPanel;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.velocity = Vector3.up * gameplaySettings.ballSpeed;

        inputPanel.pointerDown
            .Where(_ => !block)
            .Subscribe(_ =>
        {
            block = true;
            lastPos = transform.position.x;

            jumpAnimation = transform.DOMoveX(-lastPos, gameplaySettings.leftRightMoveDuration)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    block = false;
                    lastPos *= -1;
                });
        })
        .AddTo(this);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Gates>() != null)
        {
            touchesGates = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Gates>() != null)
        {
            touchesGates = false;
        }
    }

    public void JumpBack()
    {
        jumpAnimation.Kill();
        jumpAnimation = rb.DOMoveX(lastPos, gameplaySettings.leftRightMoveDuration)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    block = false;
                });
    }
}
