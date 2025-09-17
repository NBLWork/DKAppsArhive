using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class FallingItemsGenerator : MonoBehaviour
{
    ChangingFloat generationInterval;

    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    Soda.Factory sodaFactory;
    [Inject]
    Bomb.Factory bombFactory;
    [Inject]
    Ball.Factory ballFactory;


    void Start()
    {
        generationInterval = new ChangingFloat(gameplaySettings.fallingItemGenerationInterval);

        Observable.FromCoroutine(GenerationCycle)
            .RepeatSafe()
            .Subscribe()
            .AddTo(this);
    }

    IEnumerator GenerationCycle()
    {
        GenerateAndDropItem();

        yield return new WaitForSeconds(generationInterval.CurrentValue);
    }

    void GenerateAndDropItem()
    {
        var randomItemName = RandomExtension.RandomElement(gameplaySettings.fallingItemsChances);

        var fallingItem = randomItemName switch
        {
            "bomb" => bombFactory.Create().GetComponent<Rigidbody2D>(),
            "ball" => ballFactory.Create().GetComponent<Rigidbody2D>(),
            "soda" => sodaFactory.Create().GetComponent<Rigidbody2D>(),
            _ => null
        };

        var xPos = RandomExtension.PickRandom(new List<float> { 0, gameplaySettings.jumpDistance, -gameplaySettings.jumpDistance });
        fallingItem.transform.position = new Vector2(xPos, transform.position.y);
        fallingItem.velocity = new Vector2(0, -gameplaySettings.fallingItemSpeed);
    }
}
