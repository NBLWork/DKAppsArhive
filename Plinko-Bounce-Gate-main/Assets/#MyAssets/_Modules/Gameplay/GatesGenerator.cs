using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class GatesGenerator : MonoBehaviour
{
    [Inject]
    GameplaySettings gameplaySettings;
    [Inject]
    Gates.Factory gatesFactory;

    void Start()
    {
        Observable.FromCoroutine(SpawnAndWait)
            .RepeatUntilDestroy(this)
            .Subscribe()
            .AddTo(this);
    }

    IEnumerator SpawnAndWait()
    {
        var gates = gatesFactory.Create();
        gates.transform.position = transform.position;

        yield return new WaitForSeconds(Random.Range(gameplaySettings.spawnInterval.x, gameplaySettings.spawnInterval.y));
    }
}
