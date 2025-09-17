using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[CreateAssetMenu(menuName = "Scriptable Objects/" + nameof(WeightedSpawnItemStrategy))]
public class WeightedSpawnItemStrategy : SpawnItemStrategy
{
    [InlineEditor]
    [SerializeField]
    WeightTable weightTable;

    public override ScriptableObject GetItemType()
    {
        return RandomExtension.RandomElement(weightTable.Table);
    }
}