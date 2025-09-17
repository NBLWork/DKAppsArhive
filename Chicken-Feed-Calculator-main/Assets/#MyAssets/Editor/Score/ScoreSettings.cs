using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(ScoreSettings))]
public class ScoreSettings : ScriptableObject
{
    public float scorePerScorePickup = 1;
    public float scoreItemGenerationInterval = 2;
}
