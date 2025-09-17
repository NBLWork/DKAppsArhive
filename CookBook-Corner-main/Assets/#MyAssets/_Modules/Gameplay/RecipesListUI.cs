using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RecipesListUI : MonoBehaviour
{
    [Inject]
    Recipes recipes;
    [Inject]
    RecipeUIButton.Factory recipeButtonFactory;

    void Start()
    {
        foreach (var recipe in recipes.recipes)
        {
            var recipeButton = recipeButtonFactory.Create();
            recipeButton.transform.SetParent(transform);
            recipeButton.transform.localScale = Vector3.one;
            recipeButton.SetRecipe(recipe);
        }
    }
}
