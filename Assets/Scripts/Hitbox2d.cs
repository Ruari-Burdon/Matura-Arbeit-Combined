using UnityEngine;
using System.Collections.Generic;
using System.Collections;

// player attack hitbox triggered by animation
public class Hitbox2D : MonoBehaviour
{
    [SerializeField] float maxActiveTime = 0.4f;
    Coroutine autoOff;
    public bool canHit = false;

    // used for lifesteal
    public event System.Action<Enemy> EnemyHit;

    PlayerBlockAttack attacker;
    HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();
    Collider2D myCollider2D;
    HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    void Start()
    {
        attacker = GetComponentInParent<PlayerBlockAttack>();
    }

    void Awake()
    {
        myCollider2D = GetComponent<Collider2D>();
        myCollider2D.enabled = false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!canHit) return;
        if (!other.CompareTag("Enemy")) return;

        Enemy enemy = other.GetComponentInParent<Enemy>();
        // stops one attack hitting enemy twice
        if (enemy == null || hitEnemies.Contains(enemy)) return;

        hitEnemies.Add(enemy);
        if (enemy.OnHit(attacker.AttackDamage)) EnemyHit?.Invoke(enemy);
    }

    public void EnableHitbox()
    {
        hitEnemies.Clear();
        canHit = true;
        // lets enemies already in hitbox be hit
        myCollider2D.enabled = false;
        myCollider2D.enabled = true;
        if (autoOff != null) StopCoroutine(autoOff);
        autoOff = StartCoroutine(AutoDisable());
    }

    public void DisableHitbox()
    {
        canHit = false;
        myCollider2D.enabled = false;
        if (autoOff != null)
        {
            StopCoroutine(autoOff);
            autoOff = null;
        }
    }

    // if animation is interrupted disable anyway
    IEnumerator AutoDisable()
    {
        yield return new WaitForSeconds(maxActiveTime);
        autoOff = null;
        DisableHitbox();
    }
}