using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(Recipe))]
public class Recipe : ScriptableObject
{
    public List<string> ingredients;
    [TextArea(10, 40)]
    public string description;
}
