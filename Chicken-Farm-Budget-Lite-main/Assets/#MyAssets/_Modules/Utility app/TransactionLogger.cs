using System;
using System.Collections.Generic;
using UnityEngine;

public static class TransactionLogger
{
    private const string LogKey = "TransactionLog";

    public static void AddTransaction(TransactionType type, decimal amount)
    {
        string date = DateTime.Now.ToString("dd.MM");
        string sign = type == TransactionType.Income ? "+" : "-";
        string formattedAmount = $"{sign}{amount:F2} ₽";

        string line = $"{date} | {type} | {formattedAmount}";

        // Get existing list
        List<string> entries = GetAllTransactions();

        // Add new
        entries.Add(line);

        // Save back
        SaveList(entries);
    }

    public static List<string> GetAllTransactions()
    {
        string json = PlayerPrefs.GetString(LogKey, "");
        if (string.IsNullOrEmpty(json))
            return new List<string>();

        return JsonUtility.FromJson<Wrapper>(json).list;
    }

    private static void SaveList(List<string> list)
    {
        Wrapper wrapper = new Wrapper { list = list };
        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(LogKey, json);
        PlayerPrefs.Save();
    }

    [Serializable]
    private class Wrapper
    {
        public List<string> list;
    }
}