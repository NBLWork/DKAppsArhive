using UnityEngine;
using Zenject;

public class ScorePickup : MonoBehaviour, IPickup
{
    [Inject]
    CurrentScore score;
    [Inject]
    ScoreSettings scoreSettings;

    public void Collect()
    {
        score.curScore.Value += scoreSettings.scorePerScorePickup;
    }
}
