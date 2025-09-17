using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Clif : MonoBehaviour
{
    [Inject]
    GameEnder gameEnder;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameEnder.Win();
        }
    }
}
