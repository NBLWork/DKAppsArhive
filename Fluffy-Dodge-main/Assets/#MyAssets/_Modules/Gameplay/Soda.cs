using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Soda : MonoBehaviour
{
    [Inject]
    CurrentScore currentScore;
    [Inject]
    GameplaySettings gameplaySettings;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            currentScore.curScore.Value += gameplaySettings.scoreForSoda;
            Destroy(gameObject);
        }
    }

    public class Factory : PlaceholderFactory<Soda>
    {
    }
}
