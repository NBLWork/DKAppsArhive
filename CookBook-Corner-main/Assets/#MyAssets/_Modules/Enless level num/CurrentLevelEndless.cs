using System;
using UniRx;
using UnityEngine;
using Zenject;

public class CurrentLevelEndless : IInitializable, ICount
{
    const int startLevel = 1;

    [Inject]
    Disposer disposer;

    public ReactiveProperty<int> curLevel = new();

    public void Initialize()
    {
        Load();
        StartSavingWhenChanged();
    }

    void Load()
    {
        curLevel.Value = PlayerPrefs.GetInt(nameof(CurrentLevelEndless), startLevel);
    }

    void StartSavingWhenChanged()
    {
        curLevel.Subscribe(level =>
        {
            PlayerPrefs.SetInt(nameof(CurrentLevelEndless), level);
        })
        .AddTo(disposer.disposables);
    }

    public IObservable<int> AsObservable()
    {
        return curLevel;
    }

    public int GetCurrentValue()
    {
        return curLevel.Value;
    }
}