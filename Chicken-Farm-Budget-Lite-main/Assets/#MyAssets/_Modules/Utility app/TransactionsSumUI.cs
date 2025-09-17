using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public enum TransactionType
{
    Income,
    Expense
}

public class TransactionsSumUI : MonoBehaviour
{
    [SerializeField]
    TransactionType transactionType;
    [SerializeField]
    TMP_Text sumText;
    [SerializeField]
    Button addAmountButton;

    [Inject]
    FinanceData financeData;
    [Inject]
    InputTransactionPanel inputTransactionPanel;

    void Start()
    {
        UpdateSum();

        addAmountButton.onClick.AsObservable()
            .Subscribe(_ =>
            {
                inputTransactionPanel.gameObject.SetActive(true);
                inputTransactionPanel.TransactionType = transactionType;
            })
            .AddTo(this);
    }

    public void UpdateSum()
    {
        if (transactionType == TransactionType.Income)
        {
            sumText.text = financeData.Income.ToString("C2");
        }
        else if (transactionType == TransactionType.Expense)
        {
            sumText.text = financeData.Expense.ToString("C2");
        }
    }
}
