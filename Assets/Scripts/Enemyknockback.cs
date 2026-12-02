using UnityEngine;
using System.Collections;

// Poseidon upgrade
public class EnemyKnockback : MonoBehaviour
{
    [SerializeField] bool canBeKnockedBack = true;
    [SerializeField] float knockbackDistance = 5f;
    [SerializeField] float knockbackSpeed = 20f;
    [SerializeField] float maxKnockbackDuration = 2f;
    float originalGravity;
    public bool CanBeKnockedBack => canBeKnockedBack;
    public bool IsActive { get; private set; } = false;

    // used for VFX and SFX
    public event System.Action<Vector2> KnockbackStarted;
    public event System.Action KnockbackEnded;
    public event System.Action<Vector2> WallSlammed;

    Rigidbody2D myRigidbody;
    Transform player;
    Enemy enemyHealth;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        enemyHealth = GetComponent<Enemy>();
    }

    public void TriggerKnockback()
    {
        StartCoroutine(Knockback());
    }

    public void CancelKnockback()
    {
        StopAllCoroutines();

        if (IsActive)
        {
            myRigidbody.gravityScale = originalGravity;
            KnockbackEnded?.Invoke();
        }
        IsActive = false;
    }

    IEnumerator Knockback()
    {
        IsActive = true;

        float sign = transform.position.x >= player.position.x ? 1f : -1f;
        Vector2 direction = new Vector2(sign, 0f);
        KnockbackStarted?.Invoke(direction);

        originalGravity = myRigidbody.gravityScale;
        // no gravity while knockback (prevents drop off)
        myRigidbody.gravityScale = 0f;
        myRigidbody.linearVelocity = Vector2.zero;

        float traveled = 0f;
        float elapsed = 0f;
        int stepsTaken = 0;
        bool blocked = false;

        // moves enemy in steps until distance covered or time runs out
        while (traveled < knockbackDistance && elapsed < maxKnockbackDuration)
        {
            if (!enemyHealth.IsAlive) break;

            Vector2 before = myRigidbody.position;
            float commandedStep = knockbackSpeed * Time.fixedDeltaTime;
            myRigidbody.MovePosition(before + direction * commandedStep);

            yield return new WaitForFixedUpdate();

            // measures how far enemy moved this step
            float actualStep = Mathf.Abs(myRigidbody.position.x - before.x);
            traveled += actualStep;
            elapsed += Time.fixedDeltaTime;
            stepsTaken++;

            // detects enemy slowdown (hit wall or other enemy)
            // movement used instead of hitboxes cause hitboxes sometimes didn't overlap (IDK why)
            if (stepsTaken > 1 && actualStep < commandedStep * 0.5f)
            {
                blocked = true;
                break;
            }
        }

        myRigidbody.gravityScale = originalGravity;
        myRigidbody.linearVelocity = Vector2.zero;
        KnockbackEnded?.Invoke();
        IsActive = false;

        // kills enemy if slammed into wall or enemy
        if (blocked && enemyHealth.IsAlive)
        {
            WallSlammed?.Invoke(direction);
            enemyHealth.Die();
        }
    }
}