using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PairOfPoints : MonoBehaviour
{
    public Transform point1;
    public Transform point2;

    public List<Transform> GetPointsInRandomOrder()
    {
        return RandomExtension.Shuffle(new List<Transform>() { point1, point2 });
    }
}
