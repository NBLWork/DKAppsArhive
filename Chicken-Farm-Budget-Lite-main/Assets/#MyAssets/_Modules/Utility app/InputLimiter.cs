using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UniRx;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class InputLimiter : MonoBehaviour
{
    [Header("Numeric Range Settings")]
    [SerializeField] private decimal minValue = 0m;
    [SerializeField] private decimal maxValue = 10000000000000m; // 10 trillion
    [SerializeField] private int decimalPlaces = 2;

    [Header("Validation Settings")]
    [SerializeField] private bool allowNegative = false;
    [SerializeField] private bool clampOnFocusLost = true;

    private TMP_InputField inputField;
    private string lastValidValue = "";
    private CompositeDisposable disposables = new CompositeDisposable();

    private void Start()
    {
        inputField = GetComponent<TMP_InputField>();

        // Set initial empty value
        inputField.text = "";
        lastValidValue = "";

        // Subscribe to input field changes
        inputField.onValueChanged.AsObservable()
            .Subscribe(OnInputChanged)
            .AddTo(disposables);

        // Subscribe to end edit (when user finishes editing)
        inputField.onEndEdit.AsObservable()
            .Subscribe(OnEndEdit)
            .AddTo(disposables);

        // Set content type to standard to allow full control over validation
        inputField.contentType = TMP_InputField.ContentType.Standard;
    }

    private void OnInputChanged(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            lastValidValue = "";
            return;
        }

        // Replace comma with dot for internal processing
        string normalizedInput = input.Replace(',', '.');

        // Check if input is valid format
        if (IsValidInput(normalizedInput))
        {
            // For partial inputs like "5." or "5.0", don't validate the numeric value yet
            if (normalizedInput.EndsWith(".") || normalizedInput.EndsWith(".0"))
            {
                lastValidValue = input; // Store original input with comma/dot
                return;
            }

            decimal value;
            if (decimal.TryParse(normalizedInput, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                // Check if value is within range
                if (value >= minValue && value <= maxValue)
                {
                    lastValidValue = input; // Store original input with comma/dot
                    return;
                }
            }
        }

        // If input is invalid, revert to last valid value
        inputField.text = lastValidValue;
        inputField.caretPosition = lastValidValue.Length;
    }

    private void OnEndEdit(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            SetValue(minValue);
            return;
        }

        // Replace comma with dot for parsing
        string normalizedInput = input.Replace(',', '.');

        decimal value;
        if (decimal.TryParse(normalizedInput, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            if (clampOnFocusLost)
            {
                // Clamp value but preserve the original input if it's valid
                if (value >= minValue && value <= maxValue)
                {
                    // Don't reformat if the value is already correct
                    decimal currentValue = GetValue();
                    if (Math.Abs(currentValue - value) < 0.0000000001m)
                    {
                        lastValidValue = input;
                        return;
                    }
                }

                value = Math.Max(minValue, Math.Min(maxValue, value));
                SetValue(value);
            }
        }
        else
        {
            SetValue(minValue);
        }
    }

    private bool IsValidInput(string input)
    {
        // Allow empty string
        if (string.IsNullOrEmpty(input))
            return true;

        // Allow single minus sign at the beginning if negative numbers are allowed
        if (allowNegative && input == "-")
            return true;

        // Allow single decimal point or comma
        if (input == "." || input == ",")
            return true;

        // Check for valid decimal number pattern (with dot or comma)
        string pattern = allowNegative ? @"^-?\d*[.,]?\d*$" : @"^\d*[.,]?\d*$";

        if (!Regex.IsMatch(input, pattern))
            return false;

        // Don't allow multiple decimal separators
        int dotCount = input.Count(c => c == '.');
        int commaCount = input.Count(c => c == ',');
        if (dotCount + commaCount > 1)
            return false;

        // Check for leading zeros (but allow single zero and zero with decimal)
        if (input.Length > 1 && input[0] == '0' && input[1] != '.' && input[1] != ',')
            return false;

        // Check for leading zeros after minus sign
        if (allowNegative && input.Length > 2 && input[0] == '-' && input[1] == '0' && input[2] != '.' && input[2] != ',')
            return false;

        // Check decimal places
        int decimalIndex = Math.Max(input.IndexOf('.'), input.IndexOf(','));
        if (decimalIndex != -1)
        {
            int currentDecimalPlaces = input.Length - decimalIndex - 1;
            if (currentDecimalPlaces > decimalPlaces)
                return false;
        }

        return true;
    }

    public void SetValue(decimal value)
    {
        value = Math.Max(minValue, Math.Min(maxValue, value));

        // Don't format if it's the initial zero value to avoid unnecessary zeros
        if (value == 0m)
        {
            inputField.text = "0";
            lastValidValue = "0";
            return;
        }

        // Convert to string without forced decimal places to avoid trailing zeros
        string formattedValue = value.ToString("0." + new string('#', decimalPlaces), CultureInfo.InvariantCulture);

        inputField.text = formattedValue;
        lastValidValue = formattedValue;
    }

    public decimal GetValue()
    {
        if (string.IsNullOrEmpty(inputField.text))
            return minValue;

        // Replace comma with dot for parsing
        string normalizedInput = inputField.text.Replace(',', '.');

        decimal value;
        if (decimal.TryParse(normalizedInput, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            return Math.Max(minValue, Math.Min(maxValue, value));
        }
        return minValue;
    }

    public void SetRange(decimal min, decimal max)
    {
        minValue = min;
        maxValue = max;

        // Clamp current value to new range
        decimal currentValue = GetValue();
        SetValue(currentValue);
    }

    public void SetDecimalPlaces(int places)
    {
        decimalPlaces = Math.Max(0, places);

        // Refresh current value with new decimal places
        decimal currentValue = GetValue();
        SetValue(currentValue);
    }

    private void OnDestroy()
    {
        disposables?.Dispose();
    }

    private void OnValidate()
    {
        // Ensure minValue is not greater than maxValue
        if (minValue > maxValue)
        {
            maxValue = minValue;
        }

        // Ensure decimal places is not negative
        decimalPlaces = Math.Max(0, decimalPlaces);
    }
}