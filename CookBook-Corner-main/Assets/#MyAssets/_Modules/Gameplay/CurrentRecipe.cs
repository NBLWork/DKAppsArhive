using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class CurrentRecipe
{
    public ReactiveProperty<Recipe> Recipe = new();
}
