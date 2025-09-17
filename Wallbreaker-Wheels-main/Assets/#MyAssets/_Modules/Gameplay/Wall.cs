using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Wall : MonoBehaviour
{
    public bool movingRight;

    float startXPos;

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    GameEnder gameEnder;

    void Start()
    {
        startXPos = transform.position.x;

        var sign = movingRight ? 1 : -1;
        GetComponent<Rigidbody2D>().velocity = new Vector2(sign * gameplaySettings.wallSpeed, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameEnder.Win();
        }
    }

    public void MoveAway()
    {
        transform.position = new Vector2(startXPos, transform.position.y);
    }
}
