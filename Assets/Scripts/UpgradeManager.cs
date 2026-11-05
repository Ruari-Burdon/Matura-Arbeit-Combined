using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [SerializeField] float critMultiplier = 2f;
    [SerializeField] int poisonDamage = 2;
    [SerializeField] float poisonDuration = 3f;
    [SerializeField] float poisonTickRate = 1f;
    List<UpgradeData> activeUpgrades = new List<UpgradeData>();
    List<int> clearedLevels = new List<int>();

    [SerializeField] UpgradeData[] allUpgrades;


    public event System.Action<UpgradeData> UpgradeAdded;
    public event System.Action UpgradesChanged;
    public event System.Action LevelsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    public void AddUpgrade(UpgradeData upgrade)
    {
        activeUpgrades.Add(upgrade);
        Debug.Log("Got upgrade: " + upgrade.upgradeName);
        UpgradeAdded?.Invoke(upgrade);
        UpgradesChanged?.Invoke();
    }

    public void ResetUpgrades()
    {
        activeUpgrades.Clear();
        UpgradesChanged?.Invoke();
        clearedLevels.Clear();
        LevelsChanged?.Invoke();
    }

    public List<string> GetUpgradeNames()
    {
        List<string> names = new List<string>();
        foreach (UpgradeData u in activeUpgrades) names.Add(u.name);
        return names;
    }

    public void RestoreUpgrades(List<string> names)
    {
        activeUpgrades.Clear();
        foreach (string n in names)
        {
            UpgradeData match = System.Array.Find(allUpgrades, u => u.name == n);
            if (match != null) activeUpgrades.Add(match);
            else Debug.LogWarning("Upgrade not found: " + n);
        }
        UpgradesChanged?.Invoke();
    }
    public bool IsLevelCleared(int buildIndex)
    {
        return clearedLevels.Contains(buildIndex);
    }

    public void MarkLevelCleared(int buildIndex)
    {
        if (clearedLevels.Contains(buildIndex)) return;
        clearedLevels.Add(buildIndex);
        LevelsChanged?.Invoke();
    }

    public List<int> GetClearedLevels()
    {
        return new List<int>(clearedLevels);
    }

    public void RestoreClearedLevels(List<int> levels)
    {
        clearedLevels = new List<int>(levels);
        LevelsChanged?.Invoke();
    }

    float Total(UpgradeType type)
    {
        float total = 0f;
        foreach (UpgradeData u in activeUpgrades)
            if (u.type == type) total += u.value;
        return total;
    }

    public float DamageMultiplier => 1f + Total(UpgradeType.DamagePercent) / 100f;
    public int BonusMaxHealth => Mathf.RoundToInt(Total(UpgradeType.MaxHealth));
    public float CritChance => Total(UpgradeType.CritChance) / 100f;
    public float CritMultiplier => critMultiplier;
    public float DamageReduction => Total(UpgradeType.DamageReduction) / 100f;
    public float MoveSpeedMultiplier => 1f + Total(UpgradeType.MoveSpeed) / 100f;
    public int HealPerKill => Mathf.RoundToInt(Total(UpgradeType.HealPerKill));
    public float LowHealthDamageMultiplier => 1f + Total(UpgradeType.LowHealthDamage) / 100f;
    public float FullHealthDamageMultiplier => 1f + Total(UpgradeType.FullHealthDamage) / 100f;
    public int PoisonDamage => poisonDamage;
    public float PoisonDuration => poisonDuration;
    public float PoisonTickRate => poisonTickRate;

    public bool HasAbility(AbilityType ability)
    {
        foreach (UpgradeData u in activeUpgrades)
            if (u.type == UpgradeType.UnlockAbility && u.ability == ability) return true;
        return false;
    }
    public bool HasUpgrade(UpgradeData upgrade)
    {
        return activeUpgrades.Contains(upgrade);
    }
    public static bool Has(AbilityType ability)
    {
        return Instance != null && Instance.HasAbility(ability);
    }


}
