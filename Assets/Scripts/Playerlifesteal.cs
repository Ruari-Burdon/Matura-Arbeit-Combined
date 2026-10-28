using System.Collections;
using UnityEngine;

public class PlayerLifesteal : MonoBehaviour
{
    [SerializeField] int lifestealAmount = 5;
    [SerializeField] bool abilityEnabled = true;

    Hitbox2D hitbox2D;
    PlayerHealth playerHealth;

    void Start()
    {
        hitbox2D = GetComponentInChildren<Hitbox2D>();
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

        if (abilityEnabled && UpgradeManager.Has(AbilityType.Lifesteal))
        {
            StartCoroutine(Lifesteal());
        }
    }

    IEnumerator Lifesteal()
    {
        playerHealth.ApplyLifesteal(lifestealAmount);
        Debug.Log("Lifesteal");
        yield return new WaitForSeconds(0.5f);
    }
}
