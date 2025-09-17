using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using Zenject;

public class Wall : MonoBehaviour
{
    SpriteRenderer sr;

    [Inject]
    GameplaySettings gameplaySettings;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public Vector2 GetRandomPointOnWall()
    {
        Vector2 spriteSize = sr.sprite.bounds.size;
        Vector2 worldSize = spriteSize * transform.lossyScale;
        Vector2 halfSize = worldSize / 2;

        var topLeft = new Vector2(-halfSize.x, halfSize.y);
        var topRight = new Vector2(halfSize.x, halfSize.y);
        topLeft = transform.TransformPoint(topLeft);
        topRight = transform.TransformPoint(topRight);

        return Vector3.Lerp(topLeft, topRight, 
            Random.Range(gameplaySettings.availableZoneOfWall.x, 
            gameplaySettings.availableZoneOfWall.y));
    }
}
