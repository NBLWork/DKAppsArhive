using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Zenject.CheatSheet;
using Zenject;

public class Obstacle : MonoBehaviour
{
    [Inject]
    GameEnder gameEnder;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameEnder.EndGame();
        }
    }

    public class Pool : MonoMemoryPool<Obstacle>
    {
        protected override void Reinitialize(Obstacle obstacle)
        {
            
        }
    }
}
