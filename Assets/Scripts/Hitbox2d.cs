using UnityEngine;
using System.Collections.Generic;

public class Hitbox2D : MonoBehaviour
{
    public bool hit = false;
    public bool canHit = false;
    [SerializeField] bool critsEnabled = true;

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
                int critChance = Random.Range(0, 4);
                hit = true;

                if (critsEnabled && critChance == 3)
                {
                    enemy.OnHit(chainLightning.playerDamage * 2);
                    Debug.Log("Crit!");
                }
                else
                {
                    enemy.OnHit(chainLightning.playerDamage);
                }

                chainLightning.TriggerChainLightning(enemy);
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
