using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(GameplaySettings))]
public class GameplaySettings : SerializedScriptableObject
{
    public Dictionary<ItemOnRoadNames, float> itemOnRoadChances;
    public ChangingFloatParams generationInterval;
    public ChangingFloatParams playerCarSpeed;
    public float leftRightPlayerCarSpeed;
    public float wallSpeed;

    [Header("General")]
    public ScreenOrientation screenOrientation = ScreenOrientation.Portrait;
    public float winScreenDelay;
    public bool stopTimeOnWinScreen;
    public float loseReloadDelay;

    [HideInInspector]
    public string privacyPolicyLink;
}