using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class NextRecipeButton : MonoBehaviour
{
    public bool reverce;

    [Inject]
    CurrentRecipe currentRecipe;
    [Inject]
    Recipes recipes;

    void Start()
    {
        GetComponent<Button>().OnClickAsObservable()
            .Subscribe(_ =>
            {
                var currentIndex = recipes.recipes.IndexOf(currentRecipe.Recipe.Value);

                var newIndex = currentIndex + (reverce ? -1 : 1);

                if (!(newIndex < 0 || newIndex >= recipes.recipes.Count))
                {
                    currentRecipe.Recipe.Value = recipes.recipes[newIndex];
                }
            })
            .AddTo(this);

        currentRecipe.Recipe
            .SelectMany(_ => Observable.NextFrame())
            .Subscribe(recipe =>
            {
                var currentIndex = recipes.recipes.IndexOf(currentRecipe.Recipe.Value);
                var lowerIndex = currentIndex - 1;
                var biggerIndex = currentIndex + 1;

                if (reverce)
                {
                    if (lowerIndex < 0)
                    {
                        GetComponent<Button>().interactable = false;
                    }
                    else
                    {
                        GetComponent<Button>().interactable = true;
                    }
                }
                else
                {
                    if (biggerIndex >= recipes.recipes.Count)
                    {
                        GetComponent<Button>().interactable = false;
                    }
                    else
                    {
                        GetComponent<Button>().interactable = true;
                    }
                }
            })
            .AddTo(this);
    }
}
