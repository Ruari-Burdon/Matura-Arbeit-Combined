// Decides enemy state
public abstract class EnemyState
{
    protected readonly EnemyAI ai;

    protected EnemyState(EnemyAI ai)
    {
        this.ai = ai;
    }

    public abstract void Tick(float distance);
}

public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(EnemyAI ai) : base(ai) { }

    public override void Tick(float distance)
    {
        ai.StopMoving();
    }
}

public class EnemyChaseState : EnemyState
{
    public EnemyChaseState(EnemyAI ai) : base(ai) { }

    public override void Tick(float distance)
    {
        ai.FacePlayer();
        ai.MoveTowardsPlayer();
    }
}

public class EnemyShootState : EnemyState
{
    public EnemyShootState(EnemyAI ai) : base(ai) { }

    public override void Tick(float distance)
    {
        ai.FacePlayer();
        ai.StopMoving();
        if (ai.AttackReady) ai.ShootAtPlayer();
    }
}

public class EnemyMeleeState : EnemyState
{
    public EnemyMeleeState(EnemyAI ai) : base(ai) { }

    public override void Tick(float distance)
    {
        ai.FacePlayer();

        if (distance > ai.attackRange) ai.MoveTowardsPlayer();
        else ai.StopMoving();

        if (distance <= ai.attackRange && ai.AttackReady) ai.Attack();
    }
}

public class EnemyHoldState : EnemyState
{
    public EnemyHoldState(EnemyAI ai) : base(ai) { }

    public override void Tick(float distance)
    {
        ai.FacePlayer();
    }
}
