using TMPro;
using UniRx;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class InputRestrictions : MonoBehaviour
{
    [Header("Range")]
    public int minValue = 1;
    public int maxValue = 500;

    public ReactiveProperty<int> Value { get; private set; } = new ReactiveProperty<int>();

    private TMP_InputField inputField;

    private void Awake()
    {
        inputField = GetComponent<TMP_InputField>();

        if (inputField.contentType != TMP_InputField.ContentType.IntegerNumber)
        {
            inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            inputField.ForceLabelUpdate();
        }

        // Подписываемся на изменения
        inputField
            .onValueChanged
            .AsObservable()
            .Subscribe(ValidateAndPublish)
            .AddTo(this);

        // Первичная проверка
        ValidateAndPublish(inputField.text);
    }

    private void ValidateAndPublish(string input)
    {
        string cleaned = "";
        foreach (char c in input)
        {
            if (char.IsDigit(c))
                cleaned += c;
        }

        cleaned = cleaned.TrimStart('0');

        if (string.IsNullOrEmpty(cleaned))
        {
            Value.Value = 0;
            return;
        }

        if (cleaned.Length > 3)
            cleaned = cleaned.Substring(0, 3);

        if (int.TryParse(cleaned, out int value))
        {
            int clamped = Mathf.Clamp(value, minValue, maxValue);

            if (clamped.ToString() != inputField.text)
            {
                inputField.text = clamped.ToString();
                inputField.caretPosition = inputField.text.Length;
            }

            Value.Value = clamped;
        }
    }
}