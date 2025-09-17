using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

public class CurrentLevelUI : MonoBehaviour
{
    [Inject]
    CurrentLevel currentLevel;

    void Start()
    {
        GetComponent<ITextSetter>().SetText(currentLevel.level.Value.ToString());
    }
}
