using UnityEngine;
using TMPro;
using UniRx;
using System.Text;

[RequireComponent(typeof(TMP_InputField))]
public class PersistentTMPInput : MonoBehaviour
{
    private TMP_InputField inputField;
    private string saveKey;

    private void Awake()
    {
        inputField = GetComponent<TMP_InputField>();

        // Генерируем уникальный ключ из полного пути объекта в иерархии
        saveKey = GetHierarchyPath(transform);

        // Загружаем сохранённый текст
        if (PlayerPrefs.HasKey(saveKey))
            inputField.text = PlayerPrefs.GetString(saveKey);

        // Сохраняем при каждом изменении текста
        inputField.onValueChanged
            .AsObservable()
            .Subscribe(text =>
            {
                PlayerPrefs.SetString(saveKey, text);
                PlayerPrefs.Save();
            })
            .AddTo(this);
    }

    private string GetHierarchyPath(Transform current)
    {
        var sb = new StringBuilder(current.name);
        while (current.parent != null)
        {
            current = current.parent;
            sb.Insert(0, current.name + "/");
        }
        return sb.ToString();
    }
}