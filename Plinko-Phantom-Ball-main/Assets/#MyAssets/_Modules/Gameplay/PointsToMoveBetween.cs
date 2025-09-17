using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointsToMoveBetween : MonoBehaviour
{
    public List<PairOfPoints> pairs;

    public List<Transform> GetRandomShuffledPairOfPoints()
    {
        return RandomExtension.PickRandom(pairs).GetPointsInRandomOrder();
    }
}
