using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class UtilityAppInstaller : MyMonoInstaller
{
    [SerializeField]
    ResultUI resultUI;
    [SerializeField]
    InputTransactionPanel inputTransactionPanel;
    [SerializeField]
    List<TransactionsSumUI> transactionsSums;

    public override void InstallBindings()
    {
        BindFromNew<FinanceData>();
        BindFromInstance(resultUI);
        BindFromInstance(inputTransactionPanel);
        BindFromInstance(transactionsSums);
    }
}