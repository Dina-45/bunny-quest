using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public float lifetime;
    public int damage;
    [HideInInspector] public float direction = 1f;

    Rigidbody2D rb;
    float age;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void OnEnable() { age = 0f; }                 // объект из пула: время жизни заново

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * speed, 0f);
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= lifetime) PoolManager.Release(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        BossController boss = other.GetComponentInParent<BossController>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
            FxManager.Spawn(Fx.Hit, transform.position);
            PoolManager.Release(gameObject);
            return;
        }

        if (other.CompareTag("Enemy"))
        {
            FxManager.Spawn(Fx.Death, other.transform.position);
            FxManager.SmallShake();
            Destroy(other.gameObject);
            PoolManager.Release(gameObject);
        }
        else if (other.CompareTag("Ground"))
        {
            PoolManager.Release(gameObject);
        }
    }
}
