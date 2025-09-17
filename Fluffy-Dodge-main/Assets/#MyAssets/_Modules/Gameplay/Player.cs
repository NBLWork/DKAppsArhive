using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class Player : MonoBehaviour
{
    public GameObject shield;

    ReactiveProperty<bool> shieldIsActive = new();

    IDisposable shieldDeactivation;

    [Inject]
    GameEnder gameEnder;
    [Inject]
    GameplaySettings gameplaySettings;

    void Start()
    {
        shieldIsActive.Subscribe(isActive =>
        {
            shield.SetActive(isActive);
        })
        .AddTo(this);
    }

    public void TakeDamage()
    {
        if (!shieldIsActive.Value)
        {
            gameEnder.Win();
        }
    }

    public void ActivateShield()
    {
        shieldDeactivation?.Dispose();

        shieldIsActive.Value = true;

        shieldDeactivation = Observable.Timer(TimeSpan.FromSeconds(gameplaySettings.shieldDuration))
            .Subscribe(_ =>
            {
                shieldIsActive.Value = false;
            })
            .AddTo(this);
    }
}
