using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(GameplaySettings))]
public class GameplaySettings : SerializedScriptableObject
{
    public float jumpDistance;
    public float jumpDuration;
    public float jumpHeight;

    public float shieldDuration;
    public float fallingItemSpeed;
    public ChangingFloatParams fallingItemGenerationInterval;

    public Dictionary<string, float> fallingItemsChances;

    public int scoreForSoda;


    [Header("General")]
    public ScreenOrientation screenOrientation = ScreenOrientation.Portrait;
    public float winScreenDelay;
    public bool stopTimeOnWinScreen;
    public float loseReloadDelay;

    [HideInInspector]
    public string privacyPolicyLink;
}