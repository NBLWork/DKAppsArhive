using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Gates : MonoBehaviour
{
    [Inject]
    PassChecker passChecker;

    void Start()
    {
        Destroy(gameObject, 10);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Ball>() != null)
        {
            passChecker.gates = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Ball>() != null)
        {
            passChecker.gates = false;
        }
    }

    public class Factory : PlaceholderFactory<Gates>
    {
    }
}
