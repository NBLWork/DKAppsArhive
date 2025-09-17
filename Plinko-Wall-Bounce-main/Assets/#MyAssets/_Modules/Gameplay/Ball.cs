using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Ball : MonoBehaviour
{
    public Vector2 posToMove;

    Rigidbody2D rb;

    [Inject]
    NextPosSelector nextPosSelector;
    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    CurrentScore score;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        posToMove = nextPosSelector.GetPositionNotOnPlayerWall();
        Move();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Wall>() != null)
        {
            posToMove = nextPosSelector.ChoseWallAndGetPosition();
            Move();

            if (collision.GetComponent<PlayerWall>() != null)
            {
                score.curScore.Value++;
            }
        }
    }

    void Move()
    {
        Vector2 curPos = transform.position;
        var direction = (posToMove - curPos).normalized;

        rb.velocity = direction * gameplaySettings.ballSpeed;
    }
    
}
