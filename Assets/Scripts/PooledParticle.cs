using UnityEngine;

// Частицы из пула: после проигрыша возвращаются в пул, а не уничтожаются.
// Добавляется автоматически в PoolManager, руками вешать не нужно.
[RequireComponent(typeof(ParticleSystem))]
public class PooledParticle : MonoBehaviour
{
    ParticleSystem ps;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.stopAction = ParticleSystemStopAction.Callback;   // вместо Destroy
    }

    void OnEnable()
    {
        ps.Clear(true);
        ps.Play(true);
    }

    void OnParticleSystemStopped()
    {
        PoolManager.Release(gameObject);
    }
}
