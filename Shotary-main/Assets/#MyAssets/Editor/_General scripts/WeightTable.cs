using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Weight Table")]
public class WeightTable : SerializedScriptableObject
{
    [OdinSerialize]
    [DictionaryDrawerSettings(
    KeyLabel = "Item",
    ValueLabel = "Weight",
    DisplayMode = DictionaryDisplayOptions.OneLine,
    IsReadOnly = false)]
    Dictionary<ScriptableObject, float> weightTable = new();

    public float this[ScriptableObject item] => weightTable[item];

    public IReadOnlyDictionary<ScriptableObject, float> Table => weightTable;
}