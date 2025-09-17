using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class MiddleLine : MonoBehaviour
{
    [Inject]
    PassChecker passChecker;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Ball>() != null)
        {
            passChecker.middleLine = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Ball>() != null)
        {
            passChecker.middleLine = false;
        }
    }
}
