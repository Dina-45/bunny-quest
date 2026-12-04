using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

// Один пул (UnityEngine.Pool.ObjectPool) на каждый префаб: пули, огненные шары, предупреждения, частицы.
// Вместо Instantiate/Destroy объекты включаются и выключаются, поэтому нет мусора для GC.
public static class PoolManager
{
    const int DefaultCapacity = 10;   // технические размеры пула, не баланс
    const int MaxSize = 100;

    static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools =
        new Dictionary<GameObject, ObjectPool<GameObject>>();
    static bool hooked;

    public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        // Для сравнения «до/после» в Profiler: без пула работает как раньше (Instantiate/Destroy)
        if (!FxManager.UsePooling) return Object.Instantiate(prefab, position, rotation);

        if (!hooked)
        {
            SceneManager.sceneUnloaded += _ => ClearAll();   // объекты старой сцены уже уничтожены
            hooked = true;
        }

        if (!pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            pool = CreatePool(prefab);
            pools.Add(prefab, pool);
        }

        GameObject go = pool.Get();
        go.transform.SetPositionAndRotation(position, rotation);   // сначала место, потом включение
        go.GetComponent<Pooled>().MarkTaken();
        go.SetActive(true);
        return go;
    }

    public static void Release(GameObject go)
    {
        if (go == null) return;
        Pooled p = go.GetComponent<Pooled>();
        if (p != null) p.Release();
        else Object.Destroy(go);                                  // объект не из пула
    }

    static ObjectPool<GameObject> CreatePool(GameObject prefab)
    {
        ObjectPool<GameObject> pool = null;
        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject go = Object.Instantiate(prefab);
                go.SetActive(false);
                go.AddComponent<Pooled>().pool = pool;
                if (go.GetComponent<ParticleSystem>() != null && go.GetComponent<PooledParticle>() == null)
                    go.AddComponent<PooledParticle>();
                return go;
            },
            actionOnRelease: go => go.SetActive(false),
            actionOnDestroy: go => { if (go != null) Object.Destroy(go); },
            collectionCheck: false,
            defaultCapacity: DefaultCapacity,
            maxSize: MaxSize);
        return pool;
    }

    static void ClearAll()
    {
        foreach (ObjectPool<GameObject> p in pools.Values) p.Clear();
        pools.Clear();
    }
}
