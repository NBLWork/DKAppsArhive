using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Bomb : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Player>().TakeDamage();
            Destroy(gameObject);
        }
    }

    public class Factory : PlaceholderFactory<Bomb>
    {
    }
}
