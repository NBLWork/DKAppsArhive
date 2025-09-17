using DG.Tweening;
using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(FormattingTextSetter))]
public class AnimationTextSetter : MonoBehaviour, ITextSetter
{
    public float duration;
    public Ease ease = Ease.Linear;
    float currentValue;
    float targetValue;
    Tweener tweener;

    FormattingTextSetter formattingTextSetter;

    void Awake()
    {
        formattingTextSetter = GetComponent<FormattingTextSetter>();
    }

    public void SetText(string text)
    {
        tweener?.Kill();

        currentValue = float.Parse(Regex.Match(formattingTextSetter.text.text, @"\d+").Value);
        targetValue = float.Parse(text);

        tweener = DOTween.To(() => currentValue, value => {
            currentValue = value;
            formattingTextSetter.SetText(Mathf.FloorToInt(currentValue).ToString());
        }, targetValue, duration);
    }
}
