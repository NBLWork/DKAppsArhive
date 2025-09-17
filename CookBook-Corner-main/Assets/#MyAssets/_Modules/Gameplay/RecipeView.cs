using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

public class RecipeView : MonoBehaviour
{
    public TMP_Text Name;
    public TMP_Text ingredients;
    public TMP_Text description;

    [Inject]
    CurrentRecipe currentRecipe;

    void Start()
    {
        currentRecipe.Recipe
            .StartWith(currentRecipe.Recipe.Value)
            .Subscribe(recipe =>
            {
                SetRecipe(recipe);
            })
            .AddTo(this);
    }

    public void SetRecipe(Recipe recipe)
    {
        Name.text = recipe.name;

        ingredients.text = "";
        foreach (var ingredient in recipe.ingredients)
        {
            ingredients.text += $"{ingredient}, ";
        }

        ingredients.text = ingredients.text.Substring(0, ingredients.text.Length - 3);

        description.text = recipe.description;
    }
}
