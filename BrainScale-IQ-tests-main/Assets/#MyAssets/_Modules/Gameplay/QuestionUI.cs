using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionUI : MonoBehaviour
{
    public TMP_Text question;

    public List<TMP_Text> options;
    public List<Button> buttons;

    public void SetData(QuestionData questionData)
    {
        question.text = questionData.question;
        
        for (int i = 0; i < options.Count; i++)
        {
            options[i].text = questionData.options[i].answer;
        }
    }
}
