using UnityEngine;
using Zenject;

[CreateAssetMenu(menuName = "Scriptable Objects/" + nameof(PickupType))]
public class PickupType : ScriptableObject
{
    public GameObject prefab;
}