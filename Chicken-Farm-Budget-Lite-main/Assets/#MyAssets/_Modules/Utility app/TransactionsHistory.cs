using UnityEngine;

public class TransactionsHistory : MonoBehaviour
{
    [SerializeField]
    HistoryTransaction historyTransactionPrefab;
    [SerializeField]
    int maxNumOfTransactions = 15;

    void Start()
    {
        var transactions = TransactionLogger.GetAllTransactions();

        for (int i = 0; i < transactions.Count && i < maxNumOfTransactions; i++)
        {
            var transaction = Instantiate(historyTransactionPrefab, transform);
            transaction.NumInList = i;
        }
    }
}
