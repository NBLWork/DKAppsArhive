//using OPS.Obfuscator.Attribute;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(GameplaySettings))]
//[DoNotObfuscateClass]
public class GameplaySettings : SerializedScriptableObject
{
    public Dictionary<BallSize, Sprite> ballSizeSprites;
    public Dictionary<BallSize, float> ballSizeScale;
    public Dictionary<BallSize, float> ballDropInterval;
    public Dictionary<int, Dictionary<BallSize, int>> numberOfBallsOnLevel;
    public float spawnXOffset;
    public float delayBeforeWinCheck;
    public Sprite normalDottedLine;
    public Sprite crossedDottedLine;

    [Header("General")]
    public ScreenOrientation screenOrientation = ScreenOrientation.Portrait;
    public float winScreenDelay;
    public bool stopTimeOnWinScreen;
    public float loseReloadDelay;

    [HideInInspector]
    public string privacyPolicyLink;
}