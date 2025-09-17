using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

public class SpawnerInstaller : MyMonoInstaller
{
    [SerializeField]
    SpawnRoot spawnRoot;
    [SerializeField]
    SpawnerConfig spawnerConfig;
    [SerializeField]
    string spawnStrategiesFolderName = "Spawner";

    public override void InstallBindings()
    {
        BindFromNew<Spawner<PickupType, IPickup>>();
        BindFromInstance(spawnerConfig);
        BindFromInstance(spawnRoot);

        var spawnStrategies = Resources.LoadAll<ScriptableObject>(spawnStrategiesFolderName);
        foreach (var spawnStrategy in spawnStrategies)
        {
            QueueForInject(spawnStrategy);
        }
    }
}
