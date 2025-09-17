using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;
using DG.Tweening;
using System;

public class FollowPosition : MonoBehaviour
{
    public float speed;

    Vector2 targetPosition;
    bool targetIsSet = false;

    Rigidbody2D rb;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        targetPosition = rb.position;
    }

    public void StartFollow(IObservable<Vector2> changingTargetPosition)
    {
        changingTargetPosition
            .Subscribe(pos => 
            {
                targetPosition = pos;
            })
            .AddTo(this);

        targetIsSet = true;
    }

    void FixedUpdate()
    {
        if (targetIsSet)
        {
            MoveTowardsTarget();
        }
    }

    void MoveTowardsTarget()
    {
        var direction = (targetPosition - rb.position).normalized;
        var step = speed * Time.fixedDeltaTime;

        var distance = Vector2.Distance(rb.position, targetPosition);

        if (distance > step)
        {
            rb.MovePosition(rb.position + direction * step);
        }
        else
        {
            rb.MovePosition(targetPosition);
        }
    }
}
