using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 10f;
    [SerializeField] int damage = 10;
    [SerializeField] float lifetime = 3f;

    Rigidbody2D myRigidBody;
    Vector2 direction;

    void Awake()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);

        Collider2D myCol = GetComponent<Collider2D>();
        Collider2D enemyCol = GetComponentInParent<Collider2D>();

        if (enemyCol != null)
        {
            Physics2D.IgnoreCollision(myCol, enemyCol);
        }
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        myRigidBody.linearVelocity = direction * bulletSpeed;
        transform.right = direction;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeHit(damage);
            }
        }
        Destroy(gameObject);
    }
}