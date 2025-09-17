using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BallDestroyCollider : MonoBehaviour
{
    [Inject]
    GameEnder gameEnder;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            collision.gameObject.SetActive(false);
            gameEnder.Lose();
        }
    }
}
