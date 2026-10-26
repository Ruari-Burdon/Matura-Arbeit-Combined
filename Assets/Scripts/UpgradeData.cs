using UnityEngine;

public enum UpgradeType
{
    DamagePercent,
    MaxHealth,
    CritChance,
    UnlockAbility,
    DamageReduction,
    MoveSpeed,
    HealPerKill,
    LowHealthDamage,
    FullHealthDamage
}

public enum AbilityType
{
    None,
    Thorns,
    Lifesteal,
    Block360,
    PoisonBlade,
    DoubleJump,
    Revive,
    Knockback
}

public enum Rarity
{
    Common,
    Rare,
    Epic,
    Legendary
}

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrades/Upgrade")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    [TextArea] public string description;
    public UpgradeType type;
    public AbilityType ability;
    public float value;
    public Sprite icon;
    public Rarity rarity;
    public UpgradeData requires;
}