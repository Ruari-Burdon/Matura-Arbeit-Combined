using UnityEngine;
using System.Collections.Generic;

public class Hitbox2D : MonoBehaviour
{
    public bool canHit = false;

    public event System.Action<Enemy> EnemyHit;

    ChainLightningAbility chainLightning;
    HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();
    Collider2D myCollider2D;

    void Start()
    {
        chainLightning = GetComponentInParent<ChainLightningAbility>();
    }

    void Awake()
    {
        myCollider2D = GetComponent<Collider2D>();
        myCollider2D.enabled = false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!canHit) return;

        if (other.CompareTag("Enemy") && !hitTargets.Contains(other))
        {
            hitTargets.Add(other);

            Enemy enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.OnHit(chainLightning.playerDamage);
                EnemyHit?.Invoke(enemy);
                Debug.Log("Hit " + other.name);
            }
        }
    }

    public void EnableHitbox()
    {
        Debug.Log("Hitbox On");

        hitTargets.Clear();
        canHit = true;
        myCollider2D.enabled = false;
        myCollider2D.enabled = true;
    }

    public void DisableHitbox()
    {
        Debug.Log("Hitbox Off");

        canHit = false;
        myCollider2D.enabled = false;
    }
}