using DG.Tweening;
using NSubstitute.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class Ball : MonoBehaviour
{
    public ReactiveProperty<bool> growthComplete = new();

    [Inject]
    InputPanel inputPanel;
    [Inject]
    GameplaySettings gameplaySettings;

    void Start()
    {
        ResetScaleAndGrowAbility();
    }

    void StartGrow()
    {
        transform.DOScale(Vector3.one, gameplaySettings.scaleDuration)
            .SetEase(Ease.Linear)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                growthComplete.Value = true;
            });
    }

    void WhenPointerDownGrowOneTime()
    {
        inputPanel.pointerDown
            .Take(1)
            .Subscribe(_ =>
            {
                StartGrow();
            })
            .AddTo(this);
    }

    public void ResetScaleAndGrowAbility()
    {
        transform.localScale = Vector3.one * gameplaySettings.startBallScale;
        WhenPointerDownGrowOneTime();
        growthComplete.Value = false;
    }
}
