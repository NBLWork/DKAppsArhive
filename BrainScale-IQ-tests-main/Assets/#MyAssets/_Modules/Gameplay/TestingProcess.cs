using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TestingProcess : IInitializable
{
    int curQuestionNum = 0;
    QuestionData curQuestion;

    [Inject]
    CurTest curTest;
    [Inject]
    QuestionUI questionUI;
    [Inject]
    Disposer disposer;
    [Inject]
    Score score;
    [Inject]
    GameEnder gameEnder;
    [Inject]
    Currency currency;

    public void Initialize()
    {
        questionUI.buttons[0].OnClickAsObservable()
            .Subscribe(_ => HandleAnswer(0))
            .AddTo(disposer.disposables);

        questionUI.buttons[1].OnClickAsObservable()
            .Subscribe(_ => HandleAnswer(1))
            .AddTo(disposer.disposables);

        questionUI.buttons[2].OnClickAsObservable()
            .Subscribe(_ => HandleAnswer(2))
            .AddTo(disposer.disposables);

        questionUI.buttons[3].OnClickAsObservable()
            .Subscribe(_ => HandleAnswer(3))
            .AddTo(disposer.disposables);

        SetNextQuestion();

        score.CurrentScore.Value = 0;
    }

    public void SetNextQuestion()
    {
        curQuestion = curTest.curTest.questions[curQuestionNum++];
        questionUI.SetData(curQuestion);
    }

    public void HandleAnswer(int optionNum)
    {
        if (curQuestion.options[optionNum].correct)
        {
            score.CurrentScore.Value++;
            currency.Num.Value++;
        }

        if (curTest.curTest.questions.Last() == curQuestion)
        {
            gameEnder.EndGame();
        }
        else
        {
            SetNextQuestion();
        }
    }
}
