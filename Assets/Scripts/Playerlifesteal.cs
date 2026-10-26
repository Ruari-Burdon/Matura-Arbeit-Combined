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
    }

    void Update()
    {
        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;

        if (hitbox2D.hit)
        {
            if (abilityEnabled && UpgradeManager.Has(AbilityType.Lifesteal))
            {
                StartCoroutine(Lifesteal());
            }
            hitbox2D.hit = false;
        }
    }

    IEnumerator Lifesteal()
    {
        playerHealth.ApplyLifesteal(lifestealAmount);
        Debug.Log("Lifesteal");
        yield return new WaitForSeconds(0.5f);
    }
}