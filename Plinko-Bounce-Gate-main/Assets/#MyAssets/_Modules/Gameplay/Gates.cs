using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Gates : MonoBehaviour
{
    [Inject]
    CurrentScore currentScore;

    void Start()
    {
        Destroy(gameObject, 10);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        currentScore.curScore.Value += 1;
    }

    public class Factory : PlaceholderFactory<Gates>
    {
    }
}
