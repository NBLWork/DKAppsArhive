using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(Recipes))]
public class Recipes : ScriptableObject
{
    public List<Recipe> recipes;
}
