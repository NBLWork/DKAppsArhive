using TMPro;
using UnityEngine;
using Zenject;

public class ResultUI : MonoBehaviour
{
    [SerializeField]
    TMP_Text resultText;

    [Inject]
    FinanceData financeData;

    void Start()
    {
        UpdateResult();
    }

    public void UpdateResult()
    {
        resultText.text = financeData.Result.ToString("C2");
    }
}
