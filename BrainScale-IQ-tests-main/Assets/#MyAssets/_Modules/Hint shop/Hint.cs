using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

public class Hint : MonoBehaviour
{
    [TextArea(4, 10)]
    public string format;
    public TMP_Text text;

    [Inject]
    AvailableTests availableTests;

    public void ShowRandomHint()
    {
        var randomTestNum = Random.Range(0, availableTests.tests.Count);
        var randomQuestionNum = Random.Range(0, availableTests.tests[randomTestNum].questions.Count);
        var randomQuestion = availableTests.tests[randomTestNum].questions[randomQuestionNum];

        var answer = randomQuestion.options.Find(option => option.correct).answer;

        text.text = string.Format(format, randomQuestion.question, answer);
    }
}
