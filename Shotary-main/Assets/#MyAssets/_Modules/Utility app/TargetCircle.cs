using UniRx.Triggers;
using UnityEngine;
using UniRx;
using Zenject;

public class TargetCircle : MonoBehaviour
{
    [field: SerializeField]
    public int scoreReward { get; private set; }
    [SerializeField]
    int sortingOrderBase = 10;
    [SerializeField]
    GameObject prefab;

    [Inject]
    Score score;
    [Inject]
    ArrowsFired arrowsFired;
    [Inject]
    LastHit lastHit;

    void Start()
    {
        GetComponent<SpriteRenderer>().sortingOrder = sortingOrderBase + scoreReward;

        var trigger = gameObject.AddComponent<ObservablePointerDownTrigger>();
        trigger
           .OnPointerDownAsObservable()
           .Subscribe(_ =>
           {
               lastHit.SetLastHit(scoreReward);
               score.AddScore(scoreReward);
               arrowsFired.AddArrowFired();

               Vector3 spawnPos = Camera.main.ScreenToWorldPoint(new Vector3(
                    _.position.x,
                    _.position.y,
                    Camera.main.nearClipPlane + 1f
                ));
               var arrow = Instantiate(prefab, spawnPos, Quaternion.identity);
               arrow.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
           })
           .AddTo(this);
    }
}
