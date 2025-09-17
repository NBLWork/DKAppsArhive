using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(FollowPosition))]
public class FollowPointer : MonoBehaviour
{
    [Inject]
    InputPanel inputPanel;

    void Start()
    {
        GetComponent<FollowPosition>()
            .StartFollow(inputPanel.pointerDown.Merge(inputPanel.drag));
    }
}
