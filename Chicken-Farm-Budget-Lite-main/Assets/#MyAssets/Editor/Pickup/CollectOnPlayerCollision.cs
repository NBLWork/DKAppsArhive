using UnityEngine;

[RequireComponent(typeof(IPickup))]
public class CollectOnPlayerCollision : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GetComponent<IPickup>().Collect();
            Destroy(gameObject);
        }
    }
}
