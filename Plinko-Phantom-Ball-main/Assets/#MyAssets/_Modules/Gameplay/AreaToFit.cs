using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class AreaToFit : MonoBehaviour
{
    public GameObject areaBorderColliders;

    List<Transform> pairOfPoints;

    Tween firstPart;
    Sequence secondPart;

    [Inject]
    GameEnder gameEnder;
    [Inject]
    PointsToMoveBetween pointsToMoveBetween;
    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    Ball ball;

    void Start()
    {
        ResetFitArea();

        

        ball.growthComplete
            .Where(complete => complete)
            .Subscribe(_ =>
            {
                StopMovement();
                areaBorderColliders.SetActive(true);
            })
            .AddTo(this);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        gameEnder.Win();
    }

    void StartFirstMoveAnimationPart()
    {
        firstPart = transform.DOMove(pairOfPoints[0].position, gameplaySettings.moveCycleDuration / 4)
            .SetEase(Ease.Linear)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                StartSecondMoveAnimationPart();
            });
    }

    private void StartSecondMoveAnimationPart()
    {
        secondPart = DOTween.Sequence();
        secondPart.Append(transform.DOMove(pairOfPoints[1].position, gameplaySettings.moveCycleDuration / 2)
            .SetEase(Ease.Linear)
            .SetLink(gameObject));
        secondPart.Append(transform.DOMove(pairOfPoints[0].position, gameplaySettings.moveCycleDuration / 2)
            .SetEase(Ease.Linear)
            .SetLink(gameObject));

        secondPart.SetLoops(-1);
    }

    void StopMovement()
    {
        firstPart?.Kill();
        secondPart?.Kill();
    }

    public void ResetFitArea()
    {
        StopMovement();
        transform.position = Vector3.zero;

        areaBorderColliders.SetActive(false);

        pairOfPoints = pointsToMoveBetween.GetRandomShuffledPairOfPoints();

        StartFirstMoveAnimationPart();
    }
}
