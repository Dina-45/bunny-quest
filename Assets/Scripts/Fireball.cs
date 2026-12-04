using UnityEngine;

public class Fireball : MonoBehaviour
{
    public Vector2 direction = Vector2.left;
    public float speed;
    public int damage;
    public float lifetime;
    public LayerMask groundMask;

    float age;

    void OnEnable() { age = 0f; }                 // объект из пула: время жизни заново

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        age += Time.deltaTime;
        if (age >= lifetime) PoolManager.Release(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out Health h)) h.TakeDamage(damage);
            PoolManager.Release(gameObject);
            return;
        }

        if (((1 << other.gameObject.layer) & groundMask) != 0)
            PoolManager.Release(gameObject);
    }
}
