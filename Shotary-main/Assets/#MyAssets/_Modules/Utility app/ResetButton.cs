using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
public class ResetButton : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().OnClickAsObservable()
            .Subscribe(_ =>
            {
                Scene currentScene = SceneManager.GetActiveScene();
                SceneManager.LoadScene(currentScene.name);
            })
            .AddTo(this);
    }
}
