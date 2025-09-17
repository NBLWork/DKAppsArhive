using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class GameEnder : IInitializable
{
    public ReactiveProperty<bool> gameOver = new();

    [Inject]
    ResultScreen resultScreen;
    [Inject]
    Disposer disposer;

    public void Initialize()
    {
        
    }

    public void EndGame()
    {
        if (!gameOver.Value)
        {
            gameOver.Value = true;

            resultScreen.Show();
        }
    }
}
