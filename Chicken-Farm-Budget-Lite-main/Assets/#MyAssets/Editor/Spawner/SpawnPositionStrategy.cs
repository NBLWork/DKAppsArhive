using UnityEngine;

public abstract class SpawnPositionStrategy : ScriptableObject
{
    [field: SerializeField]
    public bool UseLocalPosition { get; protected set; }
    public abstract Vector3 GetPosition();
}
