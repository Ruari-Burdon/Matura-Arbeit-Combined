public interface IEnemyCombatStyle
{
    EnemyState ChooseState(EnemyAI ai, float distance);
}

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

public class PassiveCombatStyle : IEnemyCombatStyle
{
    public EnemyState ChooseState(EnemyAI ai, float distance)
    {
        if (distance > ai.DetectRange) return ai.IdleState;
        return ai.HoldState;
    }
}
