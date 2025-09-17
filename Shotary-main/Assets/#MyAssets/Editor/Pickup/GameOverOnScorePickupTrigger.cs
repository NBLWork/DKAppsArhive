using UnityEngine;
using Zenject;

public class GameOverOnScorePickupTrigger : MonoBehaviour
{
    [Inject]
    GameEnder gameEnder;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<ScorePickup>() != null)
        {
            gameEnder.Win();
        }
    }
}
