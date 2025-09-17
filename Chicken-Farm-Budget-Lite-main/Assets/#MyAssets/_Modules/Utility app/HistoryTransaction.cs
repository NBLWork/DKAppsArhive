using UnityEngine;

public class HistoryTransaction : MonoBehaviour
{
    [field : SerializeField]
    public int NumInList { get; set; }

    void Start()
    {
        GetComponentInChildren<TMPro.TMP_Text>().text = TransactionLogger.GetAllTransactions()[NumInList];
    }
}
