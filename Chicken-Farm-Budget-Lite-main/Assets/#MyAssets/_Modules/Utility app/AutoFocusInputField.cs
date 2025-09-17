using UnityEngine;
using TMPro;
using System.Collections;

public class AutoFocusInputField : MonoBehaviour
{
    public TMP_InputField inputField;

    void OnEnable()
    {
        StartCoroutine(FocusNextFrame());
    }

    IEnumerator FocusNextFrame()
    {
        yield return null; // ждём один кадр
        inputField.ActivateInputField();
    }
}