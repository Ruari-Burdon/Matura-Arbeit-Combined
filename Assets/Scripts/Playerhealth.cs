using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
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

    public event System.Action<int, int> HealthChanged;
    public event System.Action Damaged;
    public event System.Action Blocked;
    public event System.Action Downed;
    public event System.Action Recovering;
    public event System.Action Died;
    public event System.Action<Vector2?> BlockedFrom;

    public PlayerLifeState AliveState { get; private set; }
    public PlayerLifeState RevivingState { get; private set; }
    public PlayerLifeState DeadState { get; private set; }
    PlayerLifeState state;

    public bool IsAlive => !(state is PlayerDeadState);
    public bool IsReviving => state is PlayerRevivingState;
    public bool IsInvulnerable { get; private set; }
    public bool CanRevive => reviveEnabled && lives > 0 && UpgradeManager.Has(AbilityType.Revive);

    static int carriedHealth = -1;
    static int carriedLives = -1;

    public static void ResetCarriedHealth() { carriedHealth = -1; carriedLives = -1; }

    public void CarryHealthOver() { carriedHealth = currentHealth; carriedLives = lives; }
    Animator myAnimator;
    PlayerBlockAttack blockAttack;
    UpgradeManager upgradeManager;


    public int GetHealth()
    {
        return currentHealth;
    }
    public void SetHealth(int value)
    {
        currentHealth = value;
        NotifyHealthChanged();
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
        AliveState = new PlayerAliveState(this);
        RevivingState = new PlayerRevivingState(this);
        DeadState = new PlayerDeadState(this);
        state = AliveState;

        if (carriedLives >= 0) lives = carriedLives;
        if (carriedHealth > 0) currentHealth = Mathf.Min(carriedHealth, TotalMaxHealth);
        else currentHealth = TotalMaxHealth;
    }

    void Start()
    {
        myAnimator = GetComponent<Animator>();
        blockAttack = GetComponent<PlayerBlockAttack>();

        upgradeManager = UpgradeManager.Instance;
        if (upgradeManager != null) upgradeManager.UpgradeAdded += OnUpgradeAdded;
    }

    void OnDestroy()
    {
        if (upgradeManager != null) upgradeManager.UpgradeAdded -= OnUpgradeAdded;
    }

    void Update()
    {
        state.Tick();
    }

    public void TakeHit(int damage, Vector2? sourcePosition = null)
    {
        state.TakeHit(damage, sourcePosition);
    }

    public void ApplyLifesteal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, TotalMaxHealth);
        NotifyHealthChanged();
    }

    public void IncreaseMaxHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, TotalMaxHealth);
        NotifyHealthChanged();
    }

    void OnUpgradeAdded(UpgradeData upgrade)
    {
        if (upgrade.type == UpgradeType.MaxHealth) IncreaseMaxHealth(Mathf.RoundToInt(upgrade.value));
    }

    public void ChangeState(PlayerLifeState newState)
    {
        state = newState;
        state.Enter();
    }

    public bool TryBlock(Vector2? sourcePosition)
    {
        if (blockAttack == null || !blockAttack.BlocksAttackFrom(sourcePosition)) return false;
        Blocked?.Invoke();
        BlockedFrom?.Invoke(sourcePosition);
        return true;
    }
    public void TakeUnblockableHit(int damage)
    {
        if (!IsAlive || IsReviving || IsInvulnerable) return;
        ApplyDamage(damage);
    }

    public void ApplyDamage(int damage)
    {
        Damaged?.Invoke();
        int reducedDamage = damage;
        if (UpgradeManager.Instance != null)
            reducedDamage = Mathf.Max(1, Mathf.RoundToInt(damage * (1f - UpgradeManager.Instance.DamageReduction)));
        StartCoroutine(FlashRed(reducedDamage));
    }

    public void ApplyHeal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, TotalMaxHealth);
        NotifyHealthChanged();
    }

    public void SetAnimationTrigger(string trigger)
    {
        myAnimator.SetTrigger(trigger);
    }

    public void NotifyDowned() => Downed?.Invoke();
    public void NotifyRecovering() => Recovering?.Invoke();
    public void NotifyDied() => Died?.Invoke();

    void NotifyHealthChanged()
    {
        HealthChanged?.Invoke(currentHealth, TotalMaxHealth);
    }

    IEnumerator FlashRed(int damage)
    {
        IsInvulnerable = true;

        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(0.2f);
        IsInvulnerable = false;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, TotalMaxHealth);
        NotifyHealthChanged();
    }
}
