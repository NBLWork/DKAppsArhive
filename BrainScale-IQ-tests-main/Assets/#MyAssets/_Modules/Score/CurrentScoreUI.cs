using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

public class CurrentScoreUI : MonoBehaviour
{
    public bool withAnimation;

    [OnValueChanged(nameof(UpdateEditorText))]
    public string format;
    TMP_Text scoreText;

    float lastSetScore;
    Tween tween;

    [Inject]
    Score score;

    void Start()
    {
        scoreText = GetComponentInChildren<TMP_Text>();

        score.CurrentScore
            .StartWith(score.CurrentScore.Value)
            .Subscribe(_ =>
            {
                if (withAnimation)
                {
                    SetUiTextWithAnimation(score.CurrentScore.Value);
                }
                else
                {
                    SetUiText(score.CurrentScore.Value);
                }
            })
            .AddTo(this);
    }

    void SetUiTextWithAnimation(float scoreNum)
    {
        SetUiTextWithAnimation((int)scoreNum);
    }

    void SetUiTextWithAnimation(int scoreNum)
    {
        tween?.Complete();

        tween = DOTween.To(
                        () => lastSetScore,
                        x => { 
                            SetUiText(x);
                        },
                        scoreNum, 0.33f)
            .SetLink(gameObject);
    }

    void SetUiText(float scoreNum)
    {
        SetUiText((int)scoreNum);
    }

    void SetUiText(int scoreNum)
    {
        scoreText.text = string.Format(format, scoreNum);
        lastSetScore = scoreNum;
    }

    void UpdateEditorText()
    {
        GetComponentInChildren<TMP_Text>().text = format.Replace("{", "").Replace("}", "");
    }
}
