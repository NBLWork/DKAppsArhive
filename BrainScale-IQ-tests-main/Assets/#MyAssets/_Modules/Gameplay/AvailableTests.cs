using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/" + nameof(AvailableTests))]
public class AvailableTests : ScriptableObject
{
    public List<TestData> tests;
}
