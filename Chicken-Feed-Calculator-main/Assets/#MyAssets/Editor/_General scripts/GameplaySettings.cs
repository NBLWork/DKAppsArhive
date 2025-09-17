using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(GameplaySettings))]
public class GameplaySettings : SerializedScriptableObject
{
    [field: SerializeField]
    public MinMax FallSpeed { get; private set; }
    [field: SerializeField]
    public Vector2 LeftJumpPos { get; private set; }
    [field: SerializeField]
    public Vector2 RightJumpPos { get; private set; }
    [field: SerializeField]
    public float JumpPower { get; private set; }
    [field: SerializeField]
    public float JumpDuration { get; private set; }

    [Header("General")]
    public ScreenOrientation screenOrientation = ScreenOrientation.Portrait;
    public float winScreenDelay;
    public bool stopTimeOnWinScreen;

    public float loseReloadDelay;

    [HideInInspector]
    public string privacyPolicyLink;
}