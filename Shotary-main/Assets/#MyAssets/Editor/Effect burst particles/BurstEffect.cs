using System.Linq;
using UnityEngine;
using Zenject;

public class BurstEffect : MonoBehaviour
{
    [Inject]
    BurstEffect.Pool burstEffectPool;

    public void Play()
    {
        GetComponent<ParticleSystem>().Play();
    }

    public void OnParticleSystemStopped()
    {
        burstEffectPool.Despawn(this);
    }

    public class Pool : MonoMemoryPool<BurstEffect>
    {
        protected override void OnSpawned(BurstEffect burstEffect)
        {
            base.OnSpawned(burstEffect);
            burstEffect.Play();
        }
    }
}
