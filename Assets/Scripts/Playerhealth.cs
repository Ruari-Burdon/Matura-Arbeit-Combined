using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] HealthBar healthBar;
    [SerializeField] SpriteRenderer spriteRenderer;

    public int maxHealth = 100;
    public int currentHealth;
    public int lives = 1;
    [SerializeField] bool reviveEnabled = true;

    public bool IsAlive { get; private set; } = true;
    public bool IsReviving { get; private set; } = false;
    bool isInvulnerable = false;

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
        currentHealth = maxHealth;
    }
    void Start()
    {
        sfx = GetComponent<PlayerSFX>();
        myAnimator = GetComponent<Animator>();
        blockAttack = GetComponent<PlayerBlockAttack>();
        playerMovement = GetComponent<PlayerMovement>();
        thorns = GetComponent<ThornsAbility>();
        healthBar.SetMaxHealth(maxHealth);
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

        thorns?.TriggerThorns();
        sfx?.PlayHurt();
        StartCoroutine(FlashRed(damage));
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
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        healthBar.SetHealth(currentHealth);
        Debug.Log(currentHealth);
    }

    void OnHeal()
    {
        if (!IsAlive || IsReviving) return;
        currentHealth += 10;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        healthBar.SetHealth(currentHealth);
        Debug.Log(currentHealth);
    }

    public void ApplyLifesteal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        healthBar.SetHealth(currentHealth);
    }

    void CheckDeath()
    {
        if (currentHealth != 0) return;
        sfx?.PlayDeath();

        if (!reviveEnabled || lives <= 0)
        {
            IsAlive = false;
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
        currentHealth = maxHealth / 2;
        healthBar.SetHealth(currentHealth);
    }

}