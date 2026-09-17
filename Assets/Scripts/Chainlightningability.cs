using System.Collections.Generic;
using UnityEngine;

public class ChainLightningAbility : MonoBehaviour
{
    [SerializeField] float chainRadius = 2f;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] bool abilityEnabled = true;
    public int playerDamage = 10;

    static readonly float[] damageMultipliers = { 0.75f, 0.5f, 0.25f };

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

            int damage = Mathf.RoundToInt(playerDamage * damageMultipliers[i]);
            nextEnemy.OnHit(damage, true);
            hitEnemies.Add(nextEnemy);
            currentEnemy = nextEnemy;
        }
    }
}