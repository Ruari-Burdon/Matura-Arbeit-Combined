using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 10f;
    [SerializeField] int damage = 10;
    [SerializeField] float lifetime = 3f;
    [SerializeField] float spriteAngleOffset = 0f;

    Rigidbody2D myRigidBody;
    Vector2 direction;
    Transform shooter;

    void Awake()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        myRigidBody.gravityScale = 0f;
        myRigidBody.freezeRotation = true;
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void SetShooter(Transform shooterTransform)
    {
        shooter = shooterTransform;

        Collider2D myCol = GetComponent<Collider2D>();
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
        if (shooter != null && other.transform.IsChildOf(shooter)) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeHit(damage, (Vector2)transform.position - direction);
            }
            Destroy(gameObject);
            return;
        }

        if (other.isTrigger) return;

        Destroy(gameObject);
    }
}