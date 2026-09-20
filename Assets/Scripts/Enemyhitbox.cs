using UnityEngine;
using System.Collections.Generic;

public class EnemyHitbox : MonoBehaviour
{
    Enemy enemy;

    bool canHit = false;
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
                Debug.Log("Enemy hit player");
            }
        }
    }

    public void EnableHitbox()
    {
        Debug.Log("Enable Enemy Hitbox");

        hitTargets.Clear();
        canHit = true;
        colliderBox.enabled = false;
        colliderBox.enabled = true;
    }

    public void DisableHitbox()
    {
        Debug.Log("Disable Enemy Hitbox");

        canHit = false;
        colliderBox.enabled = false;
    }
}