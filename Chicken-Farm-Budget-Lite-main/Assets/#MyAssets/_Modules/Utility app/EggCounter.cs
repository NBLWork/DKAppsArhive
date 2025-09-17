using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class EggCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private Button addButton;
    [SerializeField] private Button deleteButton;

    private readonly ReactiveProperty<int> eggCount = new ReactiveProperty<int>();

    private const string SaveKey = "EggCount";

    void Start()
    {
        eggCount.Value = PlayerPrefs.GetInt(SaveKey, 0);

        eggCount.Subscribe(count =>
        {
            counterText.text = count.ToString();
            PlayerPrefs.SetInt(SaveKey, count);
            PlayerPrefs.Save();
        }).AddTo(this);

        addButton.OnClickAsObservable()
            .Subscribe(_ => eggCount.Value++)
            .AddTo(this);

        deleteButton.OnClickAsObservable()
            .Subscribe(_ => eggCount.Value = 0)
            .AddTo(this);
    }
}
