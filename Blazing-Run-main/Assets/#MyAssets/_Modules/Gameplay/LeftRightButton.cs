using System.Collections;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
public class LeftRightButton : MonoBehaviour
{
    public bool isRight;

    [Inject]
    PlayerCar playerCar;
    [Inject]
    GameplaySettings gameplaySettings;

    void Start()
    {
        var button = GetComponent<Button>();
        var rb = playerCar.GetComponent<Rigidbody2D>();
        var direction = isRight ? 1 : -1;

        button.OnPointerDownAsObservable()
            .Subscribe(_ =>
            {
                rb.velocity = new Vector2(gameplaySettings.leftRightPlayerCarSpeed * direction, rb.velocity.y);
            })
            .AddTo(this);

        button.OnPointerUpAsObservable()
            .Subscribe(_ =>
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
            })
            .AddTo(this);
    }
}
