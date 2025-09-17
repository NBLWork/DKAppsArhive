using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class ObstacleGenerator : MonoBehaviour
{
    [Inject]
    Obstacle.Pool obstaclePool;
    [Inject]
    GameplaySettings gameplaySettings;

    void Start()
    {
        Observable.Interval(TimeSpan.FromSeconds(gameplaySettings.spawnInterval))
            .Subscribe(_ =>
            {
                var obstacle = obstaclePool.Spawn();

                var randomXPos = UnityEngine.Random.Range(gameplaySettings.spawnXPos.x, gameplaySettings.spawnXPos.y);

                obstacle.transform.position = new Vector3(randomXPos, transform.position.y);
                obstacle.GetComponent<SpriteRenderer>().sprite =
                    gameplaySettings.skins[UnityEngine.Random.Range(0, gameplaySettings.skins.Count)];
            })
            .AddTo(this);
    }
}
