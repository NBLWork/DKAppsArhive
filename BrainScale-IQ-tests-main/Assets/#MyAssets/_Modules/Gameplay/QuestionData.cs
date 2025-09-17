using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Option
{
    [HideLabel]
    [HorizontalGroup(MarginLeft = 10, MarginRight = 5, Width = 0.05f)]
    public bool correct;

    [HideLabel]
    [MultiLineProperty(2)]
    [HorizontalGroup]
    public string answer;
}

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(QuestionData))]
public class QuestionData : SerializedScriptableObject
{
    [MultiLineProperty(10)]
    public string question;
    public List<Option> options;
}
