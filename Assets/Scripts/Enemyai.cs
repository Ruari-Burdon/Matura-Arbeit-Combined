using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] public float attackRange = 2f;
    [SerializeField] float shootRange = 6f;
    [SerializeField] float chargeRange = 4f;
    [SerializeField] float detectRange = 10f;
    [SerializeField] EnemyHitbox hitbox;
    [SerializeField] Transform Gun;
    [SerializeField] GameObject Bullet;
    public float attackCooldown = 1.5f;
    public float moveSpeed = 2f;
    [SerializeField] bool canShoot = true;
    [SerializeField] bool canMelee = true;
    [SerializeField] float facingDeadzone = 0.2f;
    [SerializeField] float horizontalDeadzone = 0.2f;
    [SerializeField] float shootTime = 0.65f;

    [Header("Step-up")]
    [SerializeField] bool canStepUp = true;
    [SerializeField] float stepHeight = 1f;
    [SerializeField] float stepClearance = 0.1f;
    [SerializeField] float stepCheckDistance = 0.2f;
    [SerializeField] float footCheckHeight = 0.25f;
    [SerializeField] float groundCheckDistance = 0.15f;
    [SerializeField] float stepDuration = 0.12f;
    [SerializeField] float contactStopDistance = 0.05f; 


    bool isSteppingUp = false;
    float lastAttackTime;

    Animator myAnimator;
    Transform player;
    Enemy enemyHealth;
    EnemyKnockback knockback;
    PlayerHealth playerHealth;
    Rigidbody2D myRigidbody;
    Collider2D bodyCollider;

    void Start()
    {
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        player = playerTransform;
        playerHealth = playerTransform.GetComponent<PlayerHealth>();

        hitbox = GetComponentInChildren<EnemyHitbox>();
        myAnimator = GetComponent<Animator>();
        enemyHealth = GetComponent<Enemy>();
        knockback = GetComponent<EnemyKnockback>();
        myRigidbody = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (!enemyHealth.IsAlive) return;
        if (knockback != null && knockback.IsActive) return;

        myRigidbody.linearVelocity = new Vector2(0f, myRigidbody.linearVelocity.y);

        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;

        float distance = Vector2.Distance(transform.position, player.position);

        float effectiveChargeRange;
        float effectiveShootRange;

        if (canShoot)
        {
            effectiveChargeRange = chargeRange;
            effectiveShootRange = shootRange;
        }
        else
        {
            effectiveChargeRange = shootRange;
            effectiveShootRange = shootRange;
        }

        if (!canMelee)
        {
            effectiveChargeRange = 0;
            effectiveShootRange = shootRange;
        }

        if (!canMelee && ! canShoot)
        {
            effectiveChargeRange = 0;
            effectiveShootRange = 0;
        }


        if (distance > detectRange)
        {
            myAnimator.SetBool("IsMoving", false);
            return;
        }


        FacePlayer();

        if (distance > effectiveShootRange && distance <= detectRange && effectiveShootRange > 0)
        {
            MoveTowardsPlayer();
            return;
        }

        if (distance > effectiveChargeRange && distance <= effectiveShootRange)
        {
            StopMoving();

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                OnShoot();
                lastAttackTime = Time.time;
                myAnimator.SetTrigger("Shoot");
            }

            return;
        }

        if (distance <= effectiveChargeRange)
        {
            if (distance > attackRange)
            {
                MoveTowardsPlayer();
            }
            else
            {
                StopMoving();
            }

            if (distance <= attackRange && Time.time >= lastAttackTime + attackCooldown)
            {
                Attack();
            }
        }
    }

    void Attack()
    {
        if (!enemyHealth.IsAlive) return;
        myAnimator.SetTrigger("Attack");
        lastAttackTime = Time.time;
    }

    void OnShoot()
    {
        StartCoroutine(Shoot());
    }

    IEnumerator Shoot()
    {
        yield return new WaitForSeconds(shootTime);
        if (!enemyHealth.IsAlive || (knockback != null && knockback.IsActive)) yield break;
        GameObject bullet = Instantiate(Bullet, Gun.position, Quaternion.identity);
        Vector2 dir = (player.position - Gun.position);
        dir.y = 0;
        dir = dir.normalized;
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        bulletScript.SetShooter(transform);
        bulletScript.SetDirection(dir);
        yield return new WaitForSeconds(0.5f);
    }

    public void EnableHitbox()
    {
        hitbox.EnableHitbox();
    }

    public void DisableHitbox()
    {
        hitbox.DisableHitbox();
    }

    void StopAttack()
    {
        hitbox.DisableHitbox();
    }

    void MoveTowardsPlayer()
    {
        if (!enemyHealth.IsAlive) return;
        if (isSteppingUp) return;


        float dirX = player.position.x - transform.position.x;
        if (TryStepUp(dirX)) return;

        if (PlayerAhead(dirX))
        {
            myAnimator.SetBool("IsMoving", false);
            return;
        }

        if (WallAhead(dirX))
        {
            myAnimator.SetBool("IsMoving", false);
            return;
        }
        if (Mathf.Abs(dirX) < horizontalDeadzone) 
        {
            myAnimator.SetBool("IsMoving", false);
            return;
        }
        Vector2 direction = new Vector2(Mathf.Sign(dirX), 0f);
        transform.position += (Vector3)direction * moveSpeed * Time.deltaTime;
        myAnimator.SetBool("IsMoving", true);
    }

    bool SolidAt(Vector2 origin, Vector2 dir, float distance)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, distance);
        foreach (RaycastHit2D h in hits)
        {
            if (h.collider.transform.IsChildOf(transform)) continue;
            if (h.collider.isTrigger) continue;
            if (h.collider.CompareTag("Player")) continue;
            if (h.collider.CompareTag("Enemy")) continue;
            return true;
        }
        return false;
    }

    bool BlockedAt(float heightAboveFeet, float dirX)
    {
        Bounds b = bodyCollider.bounds;
        Vector2 origin = new Vector2(b.center.x, b.min.y + heightAboveFeet);
        Vector2 forward = new Vector2(Mathf.Sign(dirX), 0f);
        return SolidAt(origin, forward, b.extents.x + stepCheckDistance);
    }

    bool PlayerAhead(float dirX)
    {
        if (Mathf.Abs(dirX) < Mathf.Epsilon) return false;

        Bounds b = bodyCollider.bounds;
        Vector2 forward = new Vector2(Mathf.Sign(dirX), 0f);

        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            b.center, b.size * 0.9f, 0f, forward, contactStopDistance);

        foreach (RaycastHit2D h in hits)
        {
            if (h.collider.isTrigger) continue;
            if (h.collider.CompareTag("Player")) return true;
        }
        return false;
    }

    bool Grounded()
    {
        Bounds b = bodyCollider.bounds;
        return SolidAt(new Vector2(b.center.x, b.min.y), Vector2.down, groundCheckDistance);
    }

    bool WallAhead(float dirX)
    {
        if (Mathf.Abs(dirX) < Mathf.Epsilon) return false;
        return BlockedAt(footCheckHeight, dirX)
            && BlockedAt(stepHeight + footCheckHeight, dirX);
    }

    bool TryStepUp(float dirX)
    {
        if (!canStepUp || isSteppingUp) return false;
        if (Mathf.Abs(dirX) < Mathf.Epsilon) return false;

        if (!Grounded()) return false;

        if (!BlockedAt(footCheckHeight, dirX)) return false;

        if (BlockedAt(stepHeight + footCheckHeight, dirX)) return false;

        StartCoroutine(StepUp());
        return true;
    }

    IEnumerator StepUp()
    {
        isSteppingUp = true;

        float climbed = 0f;
        float target = stepHeight + stepClearance;

        while (climbed < target)
        {
            if (!enemyHealth.IsAlive) break;
            if (knockback != null && knockback.IsActive) break;

            float delta = Mathf.Min((target / stepDuration) * Time.deltaTime, target - climbed);

            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, 0f);
            transform.position += new Vector3(0f, delta, 0f);
            climbed += delta;

            yield return null;
        }

        isSteppingUp = false;
    }

    void StopMoving()
    {
        myAnimator.SetBool("IsMoving", false);
    }

    void FacePlayer()
    {
        if (!enemyHealth.IsAlive) return;

        float dx = player.position.x - transform.position.x;

        if (Mathf.Abs(dx) < facingDeadzone) return;

        transform.localScale = dx > 0
            ? new Vector3(-1, 1, 1)
            : new Vector3(1, 1, 1);
    }
}