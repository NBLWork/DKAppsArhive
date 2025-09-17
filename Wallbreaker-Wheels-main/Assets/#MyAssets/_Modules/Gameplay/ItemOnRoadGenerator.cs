using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class ItemOnRoadGenerator : MonoBehaviour
{
    [Inject]
    ChangingFloat generationInterval;
    [Inject]
    ItemOnRoad.Factory itemOnRoadFactory;
    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    ScreenBorders screenBorders;

    void Start()
    {
        Observable.FromCoroutine(GenerateAndWait)
            .Repeat()
            .Subscribe(_ => Debug.Log("furry"))
            .AddTo(this);
    }

    IEnumerator GenerateAndWait()
    {
        Generate();

        yield return new WaitForSeconds(generationInterval.CurrentValue);
    }

    void Generate()
    {
        var itemOnRoadType = RandomExtension.RandomElement(gameplaySettings.itemOnRoadChances);
        var itemOnRoad = itemOnRoadFactory.Create(itemOnRoadType);

        var itemWidth = itemOnRoad.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
        var randomXPos = screenBorders.GetRandomXInBorders(itemWidth / 2);
        itemOnRoad.transform.localPosition = new Vector2(randomXPos, transform.position.y);
    }
}
