using System;
using UniRx;
using UnityEngine;
using Zenject;

public enum Axis2D
{
    X,
    Y
}

[RequireComponent(typeof(FollowPosition))]
public class FollowPointerWithinAxes : MonoBehaviour
{
    public Axis2D axis;
    public MinMax restrictions;

    Rigidbody2D rb;

    [Inject]
    InputPanel inputPanel;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        IObservable<Vector2> posToMoveObs = inputPanel.pointerDown
            .Merge(inputPanel.drag)
            .Select(pos =>
            { 
                if (axis == Axis2D.X)
                {
                    return new Vector2(Mathf.Clamp(pos.x, restrictions.min, restrictions.max), rb.position.y);
                }
                else
                {
                    return new Vector2(rb.position.x, Mathf.Clamp(pos.y, restrictions.min, restrictions.max));
                }
            })
            .DistinctUntilChanged();

        GetComponent<FollowPosition>()
                    .StartFollow(posToMoveObs);
    }
}
