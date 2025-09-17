using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(LevelPanel))]
public class LevelPanelText : MonoBehaviour
{
    void Start()
    {
        var levelPanel = GetComponent<LevelPanel>();
        var text = GetComponentInChildren<ITextSetter>();

        text.SetText(levelPanel.level.ToString());
    }
}
