using UnityEngine;
using Zenject;

public class GameOverPickup : MonoBehaviour, IPickup
{
    [Inject]
    GameEnder gameEnder;

    public void Collect()
    {
        gameEnder.Win();
    }
}
