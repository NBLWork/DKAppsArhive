using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class PlayerWall : MonoBehaviour
{
    bool canBeTurnedOn = true;

    Collider2D wallCollider;
    SpriteRenderer sr;

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    InputPanel inputPanel;

    void Start()
    {
        wallCollider = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        inputPanel.pointerDown
            .Where(_ => canBeTurnedOn)
            .Subscribe(_ =>
            {
                TurnOn();
                Reload();
                TurnOffAfterTime();
            })
            .AddTo(this);

        TurnOff();
    }

    void Reload()
    {
        canBeTurnedOn = false;

        Observable.Timer(TimeSpan.FromSeconds(gameplaySettings.playerWallReloadTime))
            .Subscribe(_ =>
            {
                canBeTurnedOn = true;
            })
            .AddTo(this);
    }

    void TurnOffAfterTime()
    {
        Observable.Timer(TimeSpan.FromSeconds(gameplaySettings.playerWallActiveTime))
            .Subscribe(_ =>
            {
                TurnOff();
            })
            .AddTo(this);
    }

    void TurnOn()
    {
        wallCollider.enabled = true;

        var color = sr.color;
        color.a = 1;
        sr.color = color;
    }

    void TurnOff()
    {
        wallCollider.enabled = false;

        var color = sr.color;
        color.a = gameplaySettings.inactivePlayerWallAlpha;
        sr.color = color;
    }
}
