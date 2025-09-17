using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/" + nameof(RandomBetweenTwoPointsSpawnPositionStrategy))]
public class RandomBetweenTwoPointsSpawnPositionStrategy : SpawnPositionStrategy
{
    [field: SerializeField]
    public Vector2 Point1 { get; private set; }
    [field: SerializeField]
    public Vector2 Point2 { get; private set; }

    public override Vector3 GetPosition()
    {
        return Vector2.Lerp(Point1, Point2, Random.Range(0f, 1f));
    }
}
