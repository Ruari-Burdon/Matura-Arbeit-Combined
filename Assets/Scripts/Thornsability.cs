using UnityEngine;

// Thorns upgrade (removed ability may be added in future) deal some dmg back when hit
public class ThornsAbility : MonoBehaviour
{
    [SerializeField] GameObject thornsVisualPrefab;
    [SerializeField] float thornsVisualDuration = 0.3f;
    [SerializeField] float thornsRadius = 2f;
    [SerializeField] int thornsDamage = 5;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] bool abilityEnabled = true;

    PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth != null) playerHealth.Damaged += OnPlayerDamaged;
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.Damaged -= OnPlayerDamaged;
    }

    void OnPlayerDamaged()
    {
        if (UpgradeManager.Has(AbilityType.Thorns)) TriggerThorns();
    }

    public void TriggerThorns()
    {
        if (!abilityEnabled) return;

        if (thornsVisualPrefab != null)
        {
            GameObject visual = Instantiate(thornsVisualPrefab, transform.position, Quaternion.identity);
            
            visual.transform.localScale = Vector3.one * thornsRadius * 2;
            Destroy(visual, thornsVisualDuration);
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, thornsRadius, enemyLayer);
        foreach (Collider2D enemy in hitEnemies)
        {
            Enemy enemyHealth = enemy.GetComponent<Enemy>();
            if (enemyHealth != null)
            {
                enemyHealth.OnHit(thornsDamage, true);
            }
        }
    }
}
