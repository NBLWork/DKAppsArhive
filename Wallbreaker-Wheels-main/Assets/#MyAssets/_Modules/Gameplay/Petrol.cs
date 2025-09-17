using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using Zenject;

public class Petrol : MonoBehaviour
{
    [Inject]
    List<Wall> walls;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            foreach (var wall in walls)
            {
                wall.MoveAway();
            }

            Destroy(gameObject);
        }
    }
}
