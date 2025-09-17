using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class DottedLine : MonoBehaviour
{
    public ReactiveCollection<Ball> ballsTouchingLine = new();

    SpriteRenderer sr;

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    List<DropBallButton> dropBallButtons;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        ballsTouchingLine.ObserveCountChanged()
            .Where(_ =>
            {
                return dropBallButtons.TrueForAll(button => button.curNumOfBalls.Value == 0);
            })
            .Subscribe(count =>
            {
                if (count > 0)
                {
                    sr.sprite = gameplaySettings.crossedDottedLine;
                }
                else
                {
                    sr.sprite = gameplaySettings.normalDottedLine;
                }
            })
            .AddTo(this);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        ballsTouchingLine.Add(collision.GetComponent<Ball>());
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        ballsTouchingLine.Remove(collision.GetComponent<Ball>());
    }
}
