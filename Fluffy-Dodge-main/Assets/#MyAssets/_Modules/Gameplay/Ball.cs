using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Ball : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Player>().ActivateShield();
            Destroy(gameObject);
        }
    }

    public class Factory : PlaceholderFactory<Ball>
    {
    }
}
