using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] public float attackRange = 2f;
    [SerializeField] float shootRange = 6f;
    [SerializeField] float chargeRange = 4f;
    [SerializeField] EnemyHitbox hitbox;
    [SerializeField] Transform Gun;
    [SerializeField] GameObject Bullet;
    public float attackCooldown = 1.5f;
    public float moveSpeed = 2f;
    [SerializeField] bool canShoot = true;
    float lastAttackTime;

    Animator myAnimator;
    Transform player;
    Enemy enemyHealth;
    EnemyKnockback knockback;
    PlayerHealth playerHealth;

    void Start()
    {
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        player = playerTransform;
        playerHealth = playerTransform.GetComponent<PlayerHealth>();

        hitbox = GetComponentInChildren<EnemyHitbox>();
        myAnimator = GetComponent<Animator>();
        enemyHealth = GetComponent<Enemy>();
        knockback = GetComponent<EnemyKnockback>();
    }

    void Update()
    {
        if (!enemyHealth.IsAlive) return;
        if (knockback != null && knockback.IsActive) return;
        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;

        float distance = Vector2.Distance(transform.position, player.position);
        float effectiveChargeRange = canShoot ? chargeRange : shootRange;

        if (distance > shootRange)
        {
            myAnimator.SetBool("IsMoving", false);
            return;
        }

        if (distance > effectiveChargeRange && distance <= shootRange)
        {
            StopMoving();

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                OnShoot();
                lastAttackTime = Time.time;
            }

            return;
        }

        FacePlayer();

        if (distance <= effectiveChargeRange)
        {
            if (distance > attackRange)
            {
                MoveTowardsPlayer();
                myAnimator.SetBool("IsMoving", true);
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
        yield return new WaitForSeconds(0.4f);
        GameObject bullet = Instantiate(Bullet, Gun.position, Quaternion.identity);
        Vector2 dir = (player.position - Gun.position);
        dir.y = 0;
        dir = dir.normalized;
        bullet.GetComponent<Bullet>().SetDirection(dir);
        yield return new WaitForSeconds(0.5f);
    }

    public void EnableHitbox()
    {
        hitbox.EnableHitbox();
        enemyHealth.damage = 10;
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
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position += (Vector3)direction * moveSpeed * Time.deltaTime;
    }

    void StopMoving()
    {
        myAnimator.SetBool("IsMoving", false);
    }

    void FacePlayer()
    {
        if (!enemyHealth.IsAlive) return;
        transform.localScale = player.position.x > transform.position.x
            ? new Vector3(-1, 1, 1)
            : new Vector3(1, 1, 1);
    }
}