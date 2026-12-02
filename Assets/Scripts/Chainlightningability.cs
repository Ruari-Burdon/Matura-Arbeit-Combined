using System.Collections.Generic;
using UnityEngine;

// removed chain lightning ability (may be added later)
public class ChainLightningAbility : MonoBehaviour
{
    [SerializeField] float chainRadius = 2f;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] bool abilityEnabled = true;

    // reduces damage by 25 each jump
    static readonly float[] damageMultipliers = { 0.75f, 0.5f, 0.25f };

    Hitbox2D[] hitboxes;
    PlayerBlockAttack attacker;

    void Start()
    {
        attacker = GetComponentInParent<PlayerBlockAttack>();
        hitboxes = GetComponentsInChildren<Hitbox2D>(true);
        foreach (Hitbox2D hitbox in hitboxes) hitbox.EnemyHit += TriggerChainLightning;
    }

    void OnDestroy()
    {
        if (hitboxes == null) return;
        foreach (Hitbox2D hitbox in hitboxes)
        {
            if (hitbox != null) hitbox.EnemyHit -= TriggerChainLightning;
        }
    }

    public void TriggerChainLightning(Enemy firstEnemy)
    {
        if (!abilityEnabled) return;

        Enemy currentEnemy = firstEnemy;
        List<Enemy> hitEnemies = new List<Enemy> { firstEnemy };

        for (int i = 0; i < damageMultipliers.Length; i++)
        {
            Collider2D[] nearby = Physics2D.OverlapCircleAll(currentEnemy.transform.position, chainRadius, enemyLayer);
            Enemy nextEnemy = null;

            foreach (Collider2D col in nearby)
            {
                Enemy e = col.GetComponent<Enemy>();
                if (e != null && !hitEnemies.Contains(e))
                {
                    nextEnemy = e;
                    break;
                }
            }

            if (nextEnemy == null) break;

            int damage = Mathf.RoundToInt(attacker.AttackDamage * damageMultipliers[i]);
            // stops chain lightning causing hit cooldown
            nextEnemy.OnHit(damage, true);
            hitEnemies.Add(nextEnemy);
            currentEnemy = nextEnemy;
        }
    }
}
