using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class FormattingTextSetter : MonoBehaviour, ITextSetter
{
    [OnValueChanged(nameof(UpdateEditorText))]
    public string format;

    public bool autoSearchForTextComponent = true;
    [HideIf(nameof(autoSearchForTextComponent))]
    public TMP_Text text;

    void Awake()
    {
        if (autoSearchForTextComponent)
        {
            text = GetComponentInChildren<TMP_Text>();
        }
    }

    public void SetText(string text)
    {
        this.text.text = string.Format(format, text);
    }

    void UpdateEditorText()
    {
        GetComponentInChildren<TMP_Text>().text =
            format.Replace("{", "")
            .Replace("}", "");
    }
}
