using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class RotationHelper : MonoBehaviour
{
    void Start()
    {
        gameObject.ObserveEveryValueChanged(gameObject => gameObject.activeSelf)
            .Subscribe(active =>
            {
                if (active)
                {
                    Screen.orientation = ScreenOrientation.AutoRotation;
                    
                }
                else
                {
                    Screen.orientation = ScreenOrientation.Portrait;
                }
            })
            .AddTo(this);
    }
}
