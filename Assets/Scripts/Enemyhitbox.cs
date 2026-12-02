using UnityEngine;
using System.Collections.Generic;

// enemy melee hitbox
public class EnemyHitbox : MonoBehaviour
{
    Enemy enemy;

    bool canHit = false;
    // stops hitting player multiple times each attack
    HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();

    Collider2D colliderBox;

    void Awake()
    {
        colliderBox = GetComponent<Collider2D>();
        colliderBox.enabled = false;
        enemy = GetComponentInParent<Enemy>();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!canHit) return;

        if (other.CompareTag("Player") && !hitTargets.Contains(other))
        {
            hitTargets.Add(other);

            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeHit(enemy.damage, enemy.transform.position);
            }
        }
    }

    public void EnableHitbox()
    {
        hitTargets.Clear();
        canHit = true;
        // ensures hitbox is off before enabling
        colliderBox.enabled = false;
        colliderBox.enabled = true;
    }

    public void DisableHitbox()
    {
        canHit = false;
        colliderBox.enabled = false;
    }
}