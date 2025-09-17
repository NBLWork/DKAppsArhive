using UnityEngine;
using Zenject;

public class RandomOnScreenSpawnPositionStrategy : SpawnPositionStrategy
{
    [SerializeField]
    SpriteRenderer sr;

    [Inject]
    ScreenBorders screenBorders;

    public override Vector3 GetPosition()
    {
        var size = sr.bounds.size;
        var offset = Mathf.Max(size.x, size.y) / 2f;

        return screenBorders.GetRandomPointInBorders(offset);
    }
}
