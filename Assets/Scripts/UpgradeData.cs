using UnityEngine;

// what an upgrade can change (including ares legendary)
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

// what a legendary upgrade can change (except ares)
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

// one upgrade as an asset created in editor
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
    // upgrade only offered when prerequisites fulfilled
    public UpgradeData requires;
}