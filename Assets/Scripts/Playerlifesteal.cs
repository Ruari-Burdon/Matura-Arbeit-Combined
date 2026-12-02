using System.Collections;
using UnityEngine;

// Aphrodite Legendary heal with every hit
public class PlayerLifesteal : MonoBehaviour
{
    [SerializeField] int lifestealAmount = 5;
    [SerializeField] bool abilityEnabled = true;
    [SerializeField] Hitbox2D hitbox2D;

    public event System.Action Lifestolen;

    PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        if (hitbox2D != null) hitbox2D.EnemyHit += OnEnemyHit;
    }

    void OnDestroy()
    {
        if (hitbox2D != null) hitbox2D.EnemyHit -= OnEnemyHit;
    }

    void OnEnemyHit(Enemy enemy)
    {

        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;
        if (!abilityEnabled || !UpgradeManager.Has(AbilityType.Lifesteal)) return;

        int before = playerHealth.currentHealth;
        playerHealth.ApplyLifesteal(lifestealAmount);
        // only if player not at full HP
        if (playerHealth.currentHealth > before) Lifestolen?.Invoke();

    }
}