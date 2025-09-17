using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

public enum FeedStage
{
    FirstSixWeeks,
    Next14Weeks,
    BeginToLay,
    MonthlyNeed
}

public class Calcpanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text textField;

    [Inject]
    InputRestrictions inputField;

    [Header("Settings")]
    public FeedStage selectedStage;

    private void Start()
    {
        if (textField == null || inputField == null)
        {
            Debug.LogWarning("TextField or InputField is not assigned.");
            return;
        }

        // Подписка на изменение текста в InputField
        inputField.Value.Subscribe(_ =>
        {
            OnInputValueChanged(_.ToString());
        })
        .AddTo(this);

        // Первоначальное значение (если пользователь ничего не ввёл)
        UpdateTextFromInput(inputField.Value.Value.ToString());
    }

    private void OnInputValueChanged(string input)
    {
        UpdateTextFromInput(input);
    }

    private void UpdateTextFromInput(string input)
    {
        if (!int.TryParse(input, out int birds) || birds < 1)
        {
            textField.text = "Please enter a valid number of birds.";
            return;
        }

        string result = selectedStage switch
        {
            FeedStage.FirstSixWeeks => ChickenFeedCalculator.YouWillNeedForTheFirstSixWeeks(birds),
            FeedStage.Next14Weeks => ChickenFeedCalculator.WhatYouWillNeedForTheNext14Weeks(birds),
            FeedStage.BeginToLay => ChickenFeedCalculator.WhenYourChickensBeginToLay(),
            FeedStage.MonthlyNeed => ChickenFeedCalculator.AndEachMonthYouWillNeed(birds),
            _ => "Invalid feed stage selected"
        };

        textField.text = result;
    }
}
