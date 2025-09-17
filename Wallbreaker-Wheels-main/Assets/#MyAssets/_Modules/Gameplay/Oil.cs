using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Oil : MonoBehaviour
{
    [Inject]
    CurrentScore score;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            score.curScore.Value++;
            Destroy(gameObject);
        }
    }
}
