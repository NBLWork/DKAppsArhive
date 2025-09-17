using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InputTransactionPanel : MonoBehaviour
{
    public TransactionType TransactionType { get; set; }

    [SerializeField]
    Button acceptButton;
    [SerializeField]
    Button cancelButton;
    [SerializeField]
    TMP_InputField inputField;

    [Inject]
    FinanceData financeData;
    [Inject]
    ResultUI resultUI;
    [Inject]
    List<TransactionsSumUI> transactionsSums;

    void Start()
    {
        cancelButton.onClick.AsObservable()
            .Subscribe(_ =>
            {
                inputField.text = string.Empty;
                gameObject.SetActive(false);
            })
            .AddTo(this);

        acceptButton.onClick.AsObservable()
            .Subscribe(_ =>
            {
                financeData.AddTransaction(TransactionType, 
                    decimal.Parse(inputField.text.Replace(",", "."), CultureInfo.InvariantCulture));
                resultUI.UpdateResult();
                TransactionLogger.AddTransaction(TransactionType, decimal.Parse(inputField.text.Replace(",", "."), CultureInfo.InvariantCulture));

                inputField.text = string.Empty;
                gameObject.SetActive(false);


                foreach (var sumUI in transactionsSums)
                {
                    sumUI.UpdateSum();
                }
            })
            .AddTo(this);
    }
}
