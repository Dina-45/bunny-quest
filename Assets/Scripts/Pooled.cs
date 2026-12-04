using UnityEngine;
using UnityEngine.Pool;


public class Pooled : MonoBehaviour
{
    [System.NonSerialized] public ObjectPool<GameObject> pool;  
    bool released;

    public void MarkTaken() { released = false; }

    public void Release()
    {
        if (released) return;          
        released = true;
        if (pool != null) pool.Release(gameObject);
        else Destroy(gameObject);
    }
}
