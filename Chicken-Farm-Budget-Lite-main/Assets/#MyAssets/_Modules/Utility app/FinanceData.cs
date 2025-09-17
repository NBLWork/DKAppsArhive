using UnityEngine;

public class FinanceData
{
    private const string IncomeKey = "Finance_Income";
    private const string ExpenseKey = "Finance_Expense";

    public decimal Income
    {
        get => decimal.Parse(PlayerPrefs.GetString(IncomeKey, "0"));
        private set
        {
            PlayerPrefs.SetString(IncomeKey, value.ToString());
            PlayerPrefs.Save();
        }
    }

    public decimal Expense
    {
        get => decimal.Parse(PlayerPrefs.GetString(ExpenseKey, "0"));
        private set
        {
            PlayerPrefs.SetString(ExpenseKey, value.ToString());
            PlayerPrefs.Save();
        }
    }

    public decimal Result => Income - Expense;

    public void AddTransaction(TransactionType transactionType, decimal amount)
    {
        if (transactionType == TransactionType.Income)
        {
            Income += amount;
        }
        else if (transactionType == TransactionType.Expense)
        {
            Expense += amount;
        }
    }
}