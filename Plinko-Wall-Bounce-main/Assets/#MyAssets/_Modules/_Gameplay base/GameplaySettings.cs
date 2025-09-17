using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(GameplaySettings))]
public class GameplaySettings : SerializedScriptableObject
{
    public float ballSpeed;
    public Vector2 availableZoneOfWall;
    public float inactivePlayerWallAlpha;
    public float playerWallActiveTime;
    public float playerWallReloadTime;

    [Header("General")]
    public ScreenOrientation screenOrientation = ScreenOrientation.Portrait;
    public float winScreenDelay;
    public bool stopTimeOnWinScreen;
    public float loseReloadDelay;

    [HideInInspector]
    public string privacyPolicyLink;
}