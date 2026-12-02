using UnityEngine;

// enemy projectile (damages player and despawns on impact)
public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 10f;
    [SerializeField] int damage = 10;
    [SerializeField] float lifetime = 3f;
    [SerializeField] float spriteAngleOffset = 0f;

    // (Observer) BulletVFX listens -> bool = hit a wall
    public event System.Action<bool> Impacted;
    public event System.Action Despawning;

    public Vector2 Direction => direction;

    Rigidbody2D myRigidBody;
    Vector2 direction;
    Transform shooter;
    bool despawned = false;

    void Awake()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        myRigidBody.gravityScale = 0f;
        myRigidBody.freezeRotation = true;
    }

    void Start()
    {
        Invoke(nameof(Despawn), lifetime);
    }

    public void SetShooter(Transform shooterTransform)
    {
        shooter = shooterTransform;

        Collider2D myCol = GetComponent<Collider2D>();
        // prevent from hitting enemy that shot it
        foreach (Collider2D col in shooterTransform.GetComponentsInChildren<Collider2D>())
        {
            Physics2D.IgnoreCollision(myCol, col);
        }
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        myRigidBody.linearVelocity = direction * bulletSpeed;
        transform.right = direction;
        transform.Rotate(0f, 0f, spriteAngleOffset);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (despawned) return;
        if (shooter != null && other.transform.IsChildOf(shooter)) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                // checks projectile direction for blocking
                player.TakeHit(damage, (Vector2)transform.position - direction);
            }
            Impacted.Invoke(false);
            Despawn();
            return;
        }
        if (other.CompareTag("Enemy"))
        {
            Impacted?.Invoke(false);
            Despawn();
            return;
        }

        // ignore other obstacles
        if (other.isTrigger) return;

        Impacted?.Invoke(true);
        Despawn();
    }

    void Despawn()
    {
        if (despawned) return;
        despawned = true;

        Despawning?.Invoke();
        Destroy(gameObject);
    }
}