using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class OrientationChanger : MonoBehaviour
{
    [SerializeField]
    ScreenOrientation screenOrientation;

    void Start()
    {
        if (Screen.orientation != screenOrientation)
        {
            Screen.orientation = screenOrientation;
        }
    }
}
