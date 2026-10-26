using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] HealthBar healthBar;
    [SerializeField] SpriteRenderer spriteRenderer;

    public int maxHealth = 100;
    public int TotalMaxHealth
    {
        get
        {
            UpgradeManager upgrades = UpgradeManager.Instance;
            return maxHealth + (upgrades != null ? upgrades.BonusMaxHealth : 0);
        }
    }
    public int currentHealth;
    public int lives = 1;
    [SerializeField] bool reviveEnabled = true;

    public bool IsAlive { get; private set; } = true;
    public bool IsReviving { get; private set; } = false;
    bool isInvulnerable = false;
    static int carriedHealth = -1;
    static int carriedLives = -1;

    public static void ResetCarriedHealth() { carriedHealth = -1; carriedLives = -1; }

    public void CarryHealthOver() { carriedHealth = currentHealth; carriedLives = lives; }
    Animator myAnimator;
    PlayerBlockAttack blockAttack;
    PlayerMovement playerMovement;
    ThornsAbility thorns;
    PlayerSFX sfx;

    
    public int GetHealth()
    {
        return currentHealth;
    }
    public void SetHealth(int value)

    {
        currentHealth = value;
    }

    public int GetLives()
    {
        return lives;
    }

    public void SetLives(int value)
    {
        lives = value;
    }

    void Awake()
    {
        if (carriedLives >= 0) lives = carriedLives;
        if (carriedHealth > 0) currentHealth = Mathf.Min(carriedHealth, TotalMaxHealth);
        else currentHealth = TotalMaxHealth;
    }
    void Start()
    {
        sfx = GetComponent<PlayerSFX>();
        myAnimator = GetComponent<Animator>();
        blockAttack = GetComponent<PlayerBlockAttack>();
        playerMovement = GetComponent<PlayerMovement>();
        thorns = GetComponent<ThornsAbility>();
        healthBar.SetMaxHealth(TotalMaxHealth);
        healthBar.SetHealth(currentHealth);
    }

    void Update()
    {
        if (!IsAlive || IsReviving) return;
        CheckDeath();
    }

    public void TakeHit(int damage, Vector2? sourcePosition = null)
    {
        if (!IsAlive || IsReviving) return;
        if (blockAttack != null && blockAttack.BlocksAttackFrom(sourcePosition))
        {
            sfx?.PlayBlock(); 
            return;
        }
        if (isInvulnerable) return;

        if (UpgradeManager.Has(AbilityType.Thorns)) thorns?.TriggerThorns();
        sfx?.PlayHurt();
        int reducedDamage = damage;
        if (UpgradeManager.Instance != null)
            reducedDamage = Mathf.Max(1, Mathf.RoundToInt(damage * (1f - UpgradeManager.Instance.DamageReduction)));
        StartCoroutine(FlashRed(reducedDamage));
    }

    IEnumerator FlashRed(int damage)
    {
        isInvulnerable = true;

        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(0.2f);
        isInvulnerable = false;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, TotalMaxHealth);
        healthBar.SetHealth(currentHealth);
        Debug.Log(currentHealth);
    }

    void OnHeal()
    {
        if (!IsAlive || IsReviving) return;
        currentHealth += 10;
        currentHealth = Mathf.Clamp(currentHealth, 0, TotalMaxHealth);
        healthBar.SetHealth(currentHealth);
        Debug.Log(currentHealth);
    }

    public void ApplyLifesteal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, TotalMaxHealth);
        healthBar.SetHealth(currentHealth);
    }

    public void IncreaseMaxHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, TotalMaxHealth);
        healthBar.SetMaxHealth(TotalMaxHealth);
        healthBar.SetHealth(currentHealth);
    }

    void CheckDeath()
    {
        if (currentHealth != 0) return;
        sfx?.PlayDeath();

        if (!reviveEnabled || lives <= 0 || !UpgradeManager.Has(AbilityType.Revive))
        {
            IsAlive = false;
            DefeatScreen defeatScreen = FindFirstObjectByType<DefeatScreen>();
            if (defeatScreen != null) 
            {
                defeatScreen.Show();
            }
            playerMovement?.StopMovement();
            myAnimator.SetTrigger("Death");
        }
        else
        {
            myAnimator.SetTrigger("Death");
            StartCoroutine(Revive());
        }
    }

    IEnumerator Revive()
    {

        IsReviving = true;
        playerMovement?.StopMovement();
        yield return new WaitForSeconds(1f);
        sfx?.PlayRevive();
        myAnimator.SetTrigger("Recover");
        yield return new WaitForSeconds(1f);
        IsReviving = false;
        lives--;
        currentHealth = TotalMaxHealth / 2;
        healthBar.SetHealth(currentHealth);
    }

}