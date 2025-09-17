using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Spike : MonoBehaviour
{
    [Inject]
    GameEnder gameEnder;

    void OnTriggerEnter2D(Collider2D collision)
    {
        var ball = collision.GetComponent<Ball>();

        if (ball != null)
        {
            ball.gameObject.SetActive(false);
            gameEnder.Win();
        }
    }
}
