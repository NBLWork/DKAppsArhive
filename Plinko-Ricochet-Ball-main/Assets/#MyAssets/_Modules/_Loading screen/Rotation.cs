using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float speed;

    RectTransform rt;

    void Start()
    {
        rt = GetComponent<RectTransform>();

        Observable.EveryUpdate()
            .Where(_ => gameObject.activeInHierarchy)
            .Subscribe(_ =>
            {
                rt.Rotate(0f, 0f, speed * Time.deltaTime);
            })
            .AddTo(this);
    }
}
