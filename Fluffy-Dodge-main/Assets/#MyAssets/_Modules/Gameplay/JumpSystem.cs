using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class JumpSystem : IInitializable
{
    bool jumpingRight;
    float nextXPos;
    float baseYPos;
    bool canJump = true;

    Rigidbody2D playerRb;

    [Inject]
    Player player;
    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    InputPanel inputPanel;
    [Inject]
    Disposer disposer;

    public void Initialize()
    {
        playerRb = player.GetComponent<Rigidbody2D>();
        baseYPos = playerRb.transform.position.y;

        inputPanel.pointerDown
            .Where(_ => canJump)
            .Subscribe(_ =>
        {
            CalcNextXPos();
            Jump();
        })
        .AddTo(disposer.disposables);
    }

    void CalcNextXPos()
    {
        if (player.transform.position.x == gameplaySettings.jumpDistance)
        {
            nextXPos = 0;
            jumpingRight = false;
        }
        else if (player.transform.position.x == -gameplaySettings.jumpDistance)
        {
            nextXPos = 0;
            jumpingRight = true;
        }
        else if (inputPanel.transform.position.x == 0)
        {
            if (jumpingRight)
            {
                nextXPos = gameplaySettings.jumpDistance;
            }
            else
            {
                nextXPos = -gameplaySettings.jumpDistance;
            }
        }
    }

    void Jump()
    {
        canJump = false;

        DOTween.To(
            () => playerRb.position.x,
            x => playerRb.position = new Vector2(x, playerRb.position.y),
            nextXPos,
            gameplaySettings.jumpDuration)
            .SetLink(player.gameObject);

        var ySequence = DOTween.Sequence();
        ySequence.Append(DOTween.To(
                () => playerRb.position.y,
                y => playerRb.position = new Vector2(playerRb.position.x, y),
                baseYPos + gameplaySettings.jumpHeight,
                gameplaySettings.jumpDuration / 2)
            );
        ySequence.Append(DOTween.To(
                () => playerRb.position.y,
                y => playerRb.position = new Vector2(playerRb.position.x, y),
                baseYPos,
                gameplaySettings.jumpDuration / 2)
            );
        ySequence.AppendCallback(() => canJump = true);
        ySequence.SetLink(player.gameObject);
    }
}
