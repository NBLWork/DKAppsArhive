using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(TestData))]
public class TestData : ScriptableObject
{
    public List<QuestionData> questions;
}
