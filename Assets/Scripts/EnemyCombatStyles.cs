// picks enemy state due to distance to player
public interface IEnemyCombatStyle
{
    EnemyState ChooseState(EnemyAI ai, float distance);
}

// shoots at range melee up close
public class HybridCombatStyle : IEnemyCombatStyle
{
    public EnemyState ChooseState(EnemyAI ai, float distance)
    {
        if (distance > ai.DetectRange) return ai.IdleState;
        if (distance > ai.ShootRange) return ai.ChaseState;
        if (distance > ai.ChargeRange) return ai.ShootState;
        return ai.MeleeState;
    }
}

public class MeleeCombatStyle : IEnemyCombatStyle
{
    public EnemyState ChooseState(EnemyAI ai, float distance)
    {
        if (distance > ai.DetectRange) return ai.IdleState;
        if (distance > ai.ShootRange) return ai.ChaseState;
        return ai.MeleeState;
    }
}

public class RangedCombatStyle : IEnemyCombatStyle
{
    public EnemyState ChooseState(EnemyAI ai, float distance)
    {
        if (distance > ai.DetectRange) return ai.IdleState;
        if (distance > ai.ShootRange) return ai.ChaseState;
        return ai.ShootState;
    }
}

// edge case prevention 
public class PassiveCombatStyle : IEnemyCombatStyle
{
    public EnemyState ChooseState(EnemyAI ai, float distance)
    {
        if (distance > ai.DetectRange) return ai.IdleState;
        return ai.HoldState;
    }
}
