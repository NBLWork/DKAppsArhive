using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class RecipeUIButton : MonoBehaviour
{
    public Recipe recipe;

    [Inject]
    CurrentRecipe currentRecipe;
    [Inject]
    ScenesController scenesController;

    public void SetRecipe(Recipe recipe)
    {
        this.recipe = recipe;

        GetComponentInChildren<TMP_Text>().text = this.recipe.name;

        GetComponent<Button>().OnClickAsObservable()
            .Subscribe(_ =>
            {
                currentRecipe.Recipe.Value = this.recipe;
                scenesController.LoadScene(Scenes.RecipeView);
            })
            .AddTo(this);
    }

    public class Factory : PlaceholderFactory<RecipeUIButton>
    {

    }
}
