using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

[CreateAssetMenu(menuName = "Scriptable Objects/" + nameof(SpawnerConfig))]
public class SpawnerConfig : ScriptableObject
{
    [InlineEditor]
    [SerializeField]
    SpawnPositionStrategy positionStrategy;
    [InlineEditor]
    [SerializeField]
    SpawnTriggerStrategy triggerStrategy;
    [InlineEditor]
    [SerializeField]
    SpawnItemStrategy itemStrategy;

    public SpawnPositionStrategy PositionStrategy => positionStrategy;
    public SpawnTriggerStrategy TriggerStrategy => triggerStrategy;
    public SpawnItemStrategy ItemStrategy => itemStrategy;

    [Inject]
    public SpawnRoot SpawnRoot { get; private set; }
}
