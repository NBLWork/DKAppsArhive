using System;
using UniRx;
using Zenject;

public class CurrentLevel : ICount
{
    public ReactiveProperty<int> level = new();

    LevelsSettings levelsSettings;

    public CurrentLevel(LevelsCompletion levelsCompletion, LevelsSettings levelsSettings)
    {
        this.levelsSettings = levelsSettings;

        level.Value = levelsCompletion.GetFirstUncompletedOrLastLevel();
    }

    public void Next()
    {
        var nextLevel = level.Value + 1;

        if (nextLevel <= levelsSettings.numberOfLevels)
        {
            level.Value = nextLevel;
        }
    }

    public IObservable<int> AsObservable()
    {
        return level.AsObservable();
    }
}
