using UnityEngine;
using System.Collections;

// hit info sent out and used for VFX and SFX
public struct EnemyHitInfo
{
    public Enemy enemy;
    public int damage;
    public bool isCrit;
    public bool fromThorns;
}

// current stats and state of enemy
public class Enemy : MonoBehaviour
{
    SpriteRenderer sr;
    Color originalColor;
    public int damage = 10;
    [SerializeField] int enemyHealth = 100;
    [SerializeField] private string enemyID;
    [SerializeField] float hitCooldown = 0.15f;
    float lastHitTime = -100f;
    [SerializeField] float enemyflashDuration = 0.1f;

    [SerializeField] string corpseLayerName = "Corpses";
    Rigidbody2D myRigidbody;
    BoxCollider2D boxCollider2D;
    Animator myAnimator;
    EnemyKnockback knockback;

    [SerializeField] AudioClip hitSound;
    [SerializeField] AudioClip deathSound;
    [SerializeField] AudioClip[] moveSound;
    [SerializeField] AudioClip attackSound;
    [SerializeField] float footstepVolume = 0.5f;
    AudioSource audioSource;

    [SerializeField] Color poisonColor = new Color(0.5f, 1f, 0.5f);
    [SerializeField] float poisonPulseTime = 0.5f;
    Coroutine poisonRoutine;
    bool isFlashing = false;

    int startingHealth;
    PlayerHealth player;

    public bool IsAlive { get; private set; } = true;

    // Observer: VFX and SFX use this for deciding effect
    public static event System.Action<Enemy> AnyEnemyDied;
    public static event System.Action<EnemyHitInfo> AnyHit;
    public event System.Action<EnemyHitInfo> Hit;
    public event System.Action<bool> Died;
    public event System.Action<bool> PoisonChanged;

    public string GetID()
    {
        return enemyID;
    }

    public int GetHealth()
    {
        return enemyHealth;
    }

    public void SetHealth(int value)
    {
        enemyHealth = value;
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        knockback = GetComponent<EnemyKnockback>();
        audioSource = GetComponent<AudioSource>();

        startingHealth = enemyHealth;
        player = FindFirstObjectByType<PlayerHealth>();
    }


    void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null || audioSource == null) return;
        audioSource.pitch = Random.Range(0.8f, 1.2f);
        audioSource.PlayOneShot(clip, volume);
    }

    public void PlayFootstep()
    {
        if (moveSound.Length == 0) return;
        PlaySound(moveSound[Random.Range(0, moveSound.Length)], footstepVolume);
    }

    // called by animation event
    public void PlayAttackSound()
    {
        PlaySound(attackSound);
    }


    // stops hit if already dead or player still on cooldown
    public bool OnHit(int playerDamage, bool fromThorns = false)
    {
        if (!IsAlive) return false;
        // stops double hits from counting
        if (!fromThorns)
        {
            if (Time.time - lastHitTime < hitCooldown) return false;
            lastHitTime = Time.time;
        }

        int finalDamage = playerDamage;
        bool isCrit = false;
        UpgradeManager upgrades = UpgradeManager.Instance;
        // handles upgrades
        if (!fromThorns && upgrades != null)
        {
            float dmg = playerDamage * upgrades.DamageMultiplier;

            // Poseidon Upgrade
            if (enemyHealth >= startingHealth)
                dmg *= upgrades.FullHealthDamageMultiplier;

            // Hades upgrade
            if (player != null && player.currentHealth < player.TotalMaxHealth * 0.5f)
                dmg *= upgrades.LowHealthDamageMultiplier;

            if (Random.value < upgrades.CritChance)
            {
                dmg *= upgrades.CritMultiplier;
                isCrit = true;
            }
            finalDamage = Mathf.RoundToInt(dmg);
        }

        PlaySound(hitSound);
        TakeDamage(finalDamage);

        EnemyHitInfo info = new EnemyHitInfo
        {
            enemy = this,
            damage = finalDamage,
            isCrit = isCrit,
            fromThorns = fromThorns
        };
        Hit?.Invoke(info);
        AnyHit?.Invoke(info);

        // poison and knockback handler
        if (!fromThorns && UpgradeManager.Has(AbilityType.PoisonBlade))
        {
            ApplyPoison(upgrades.PoisonDamage, upgrades.PoisonDuration, upgrades.PoisonTickRate);
        }

        if (!fromThorns && knockback != null && knockback.CanBeKnockedBack
            && UpgradeManager.Has(AbilityType.Knockback) && Random.value <= 0.15f)
        {
            knockback.TriggerKnockback();
        }

        return true;
    }

    void TakeDamage(int amount)
    {
        enemyHealth -= amount;
        StartCoroutine(Flash());
        if (enemyHealth <= 0) StartCoroutine(DieAfterFlash());
    }

    // enemy flash red
    IEnumerator Flash()
    {
        isFlashing = true;
        sr.color = Color.red;
        yield return new WaitForSeconds(enemyflashDuration);
        sr.color = originalColor;
        isFlashing = false;
    }

    // stops enemy dying before flash
    IEnumerator DieAfterFlash()
    {
        yield return new WaitForSeconds(enemyflashDuration);
        Die();
    }


    public void ApplyPoison(int damagePerTick, float duration, float tickRate)
    {
        if (!IsAlive) return;
        if (poisonRoutine != null) StopCoroutine(poisonRoutine);
        poisonRoutine = StartCoroutine(Poison(damagePerTick, duration, tickRate));
    }

    IEnumerator Poison(int damagePerTick, float duration, float tickRate)
    {
        PoisonChanged?.Invoke(true);
        float elapsed = 0f;
        while (elapsed < duration && IsAlive)
        {
            yield return new WaitForSeconds(tickRate);
            elapsed += tickRate;
            if (!IsAlive) break;

            enemyHealth -= damagePerTick;
            StartCoroutine(PoisonPulse());
            if (enemyHealth <= 0) Die();
        }
        poisonRoutine = null;
    }

    // enemy pulse green when poisoned override if flash red
    IEnumerator PoisonPulse()
    {
        float t = 0f;
        while (t < poisonPulseTime)
        {
            t += Time.deltaTime;
            float amount = Mathf.Sin(t / poisonPulseTime * Mathf.PI);
            if (!isFlashing) sr.color = Color.Lerp(originalColor, poisonColor, amount);
            yield return null;
        }
        if (!isFlashing) sr.color = originalColor;
    }


    // stops dead enemies playing death sound or animation when scene loaded
    public void Die(bool instant = false)
    {
        if (!IsAlive) return;

        IsAlive = false;
        if (poisonRoutine != null)
        {
            StopCoroutine(poisonRoutine);
            poisonRoutine = null;
            PoisonChanged?.Invoke(false);
        }
        EnemyHitbox attackHitbox = GetComponentInChildren<EnemyHitbox>();
        if (attackHitbox != null) attackHitbox.DisableHitbox();
        knockback?.CancelKnockback();

        // corpse can't be moved and on separate layer (no texture fighting)
        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.constraints |= RigidbodyConstraints2D.FreezePositionX;
        int layerIndex = LayerMask.NameToLayer(corpseLayerName);
        if (layerIndex != -1)
        {
            gameObject.layer = layerIndex;
        }
        else
        {
            Debug.LogWarning("Layer '" + corpseLayerName + "' not found");
        }

        myAnimator.SetTrigger("Death");
        if (instant)
        {
            // skip to end of death animation if scene reloaded
            myAnimator.Update(0f);
            AnimatorStateInfo state = myAnimator.IsInTransition(0)
                ? myAnimator.GetNextAnimatorStateInfo(0)
                : myAnimator.GetCurrentAnimatorStateInfo(0);
            myAnimator.Play(state.fullPathHash, 0, 1f);
        }

        if (!instant)
        {
            PlaySound(deathSound);
            HealPlayerOnKill();
        }

        AnyEnemyDied?.Invoke(this);
        Died?.Invoke(instant);
    }

    // Aphrodite upgrade
    void HealPlayerOnKill()
    {
        UpgradeManager upgrades = UpgradeManager.Instance;
        if (upgrades == null || upgrades.HealPerKill <= 0) return;
        if (player != null && player.IsAlive) player.ApplyLifesteal(upgrades.HealPerKill);
    }
}