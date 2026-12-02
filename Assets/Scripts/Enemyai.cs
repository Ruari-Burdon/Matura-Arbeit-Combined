using UnityEngine;
using System.Collections;

// enemy AI (combat and movement)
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

    [Header("Step-up")]
    [SerializeField] bool canStepUp = true;
    [SerializeField] float stepHeight = 1f;
    [SerializeField] float stepClearance = 0.1f;
    [SerializeField] float stepCheckDistance = 0.2f;
    [SerializeField] float footCheckHeight = 0.25f;
    [SerializeField] float groundCheckDistance = 0.15f;
    [SerializeField] float stepDuration = 0.12f;
    [SerializeField] float contactStopDistance = 0.05f;
    // random cooldown between AttackcooldownMax and attackCooldown for stone golem variable time attacks
    [SerializeField] float attackCooldownMax = 0f;
    float currentCooldown;


    bool isSteppingUp = false;
    float lastAttackTime;

    Animator myAnimator;
    Transform player;
    Enemy enemyHealth;
    EnemyKnockback knockback;
    PlayerHealth playerHealth;
    Rigidbody2D myRigidbody;
    Collider2D bodyCollider;
    IEnemyCombatStyle combatStyle;
    EnemyState currentState;

    public EnemyState IdleState { get; private set; }
    public EnemyState ChaseState { get; private set; }
    public EnemyState ShootState { get; private set; }
    public EnemyState MeleeState { get; private set; }
    public EnemyState HoldState { get; private set; }

    public float DetectRange => detectRange;
    public float ShootRange => shootRange;
    public float ChargeRange => chargeRange;
    public bool AttackReady => Time.time >= lastAttackTime + currentCooldown;
    void Start()
    {
        Transform playerTransform = GameObject.FindFirstObjectByType<PlayerHealth>().transform;
        player = playerTransform;
        playerHealth = playerTransform.GetComponent<PlayerHealth>();

        hitbox = GetComponentInChildren<EnemyHitbox>();
        myAnimator = GetComponent<Animator>();
        enemyHealth = GetComponent<Enemy>();
        knockback = GetComponent<EnemyKnockback>();
        myRigidbody = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();

        IdleState = new EnemyIdleState(this);
        ChaseState = new EnemyChaseState(this);
        ShootState = new EnemyShootState(this);
        MeleeState = new EnemyMeleeState(this);
        HoldState = new EnemyHoldState(this);
        currentState = IdleState;
        combatStyle = ChooseCombatStyle();
        currentCooldown = attackCooldown;
    }

    // determines enemy type (shoot / melee / both / neither)
    IEnemyCombatStyle ChooseCombatStyle()
    {
        if (canShoot && canMelee) return new HybridCombatStyle();
        if (canMelee) return new MeleeCombatStyle();
        if (canShoot) return new RangedCombatStyle();
        return new PassiveCombatStyle();
    }

    void Update()
    {
        if (playerHealth == null) return;
        if (!enemyHealth.IsAlive) return;
        // stops enemy AI stopping knockback
        if (knockback != null && knockback.IsActive) return;

        // stop sideways sliding
        myRigidbody.linearVelocity = new Vector2(0f, myRigidbody.linearVelocity.y);

        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;

        float distance = Vector2.Distance(transform.position, player.position);

        currentState = combatStyle.ChooseState(this, distance);
        currentState.Tick(distance);
    }

    public void Attack()
    {
        if (!enemyHealth.IsAlive) return;
        myAnimator.SetTrigger("Attack");
        lastAttackTime = Time.time;
        RollCooldown();
    }
    void RollCooldown()
    {
        currentCooldown = attackCooldownMax > attackCooldown
            ? Random.Range(attackCooldown, attackCooldownMax)
            : attackCooldown;
    }

    public void ShootAtPlayer()
    {
        lastAttackTime = Time.time;
        myAnimator.SetTrigger("Shoot");
    }

    // call on animation event
    public void FireProjectile()
    {
        if (!enemyHealth.IsAlive || (knockback != null && knockback.IsActive)) return;

        GameObject bullet = Instantiate(Bullet, Gun.position, Quaternion.identity);
        Vector2 dir = player.position - Gun.position;
        // arrows go straight sideways
        dir.y = 0;
        dir = dir.normalized;

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        bulletScript.SetShooter(transform);
        bulletScript.SetDirection(dir);
    }

    // called by animation events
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

    public void MoveTowardsPlayer()
    {
        if (!enemyHealth.IsAlive) return;
        if (isSteppingUp) return;

        float dirX = player.position.x - transform.position.x;
        if (TryStepUp(dirX)) return;

        // stop enemy pushing player if too close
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
        myRigidbody.linearVelocity = new Vector2(direction.x * moveSpeed, myRigidbody.linearVelocity.y);
        myAnimator.SetBool("IsMoving", true);
    }

    // detect terrain so enemy can move and jump up tiles (step up system made by Claude)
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

    // detects wall too high to jump up
    bool WallAhead(float dirX)
    {
        if (Mathf.Abs(dirX) < Mathf.Epsilon) return false;
        return BlockedAt(footCheckHeight, dirX)
            && BlockedAt(stepHeight + footCheckHeight, dirX);
    }

    // detects walls enemy can step up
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

            // moves up evenly over stepDuration
            float delta = Mathf.Min((target / stepDuration) * Time.deltaTime, target - climbed);

            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, 0f);
            transform.position += new Vector3(0f, delta, 0f);
            climbed += delta;

            yield return null;
        }

        isSteppingUp = false;
    }

    public void StopMoving()
    {
        myAnimator.SetBool("IsMoving", false);
    }

    public void FacePlayer()
    {
        if (!enemyHealth.IsAlive) return;

        float dx = player.position.x - transform.position.x;

        if (Mathf.Abs(dx) < facingDeadzone) return;

        // flip sprite to face player
        transform.localScale = dx > 0
            ? new Vector3(-1, 1, 1)
            : new Vector3(1, 1, 1);
    }
}