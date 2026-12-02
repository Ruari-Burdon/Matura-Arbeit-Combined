using System.Collections;
using UnityEngine;

// player states (alive or dead)
public abstract class PlayerLifeState
{
    protected readonly PlayerHealth health;

    protected PlayerLifeState(PlayerHealth health)
    {
        this.health = health;
    }

    public virtual void Enter() { }
    public virtual void Tick() { }
    public virtual void TakeHit(int damage, Vector2? sourcePosition) { }
    public virtual void Heal(int amount) { }
}

public class PlayerAliveState : PlayerLifeState
{
    public PlayerAliveState(PlayerHealth health) : base(health) { }

    public override void Tick()
    {
        // if HP = 0 revive or die
        if (health.currentHealth != 0) return;

        health.NotifyDowned();

        if (health.CanRevive) health.ChangeState(health.RevivingState);
        else health.ChangeState(health.DeadState);
    }

    public override void TakeHit(int damage, Vector2? sourcePosition)
    {
        // no damage from blocked attacks
        if (health.TryBlock(sourcePosition)) return;
        if (health.IsInvulnerable) return;
        health.ApplyDamage(damage);
    }

    public override void Heal(int amount)
    {
        health.ApplyHeal(amount);
    }
}

public class PlayerRevivingState : PlayerLifeState
{
    public PlayerRevivingState(PlayerHealth health) : base(health) { }

    public override void Enter()
    {
        health.SetAnimationTrigger("Death");
        health.StartCoroutine(Revive());
    }

    // play death animation then revive animation and continue with half HP
    IEnumerator Revive()
    {
        yield return new WaitForSeconds(1f);
        health.NotifyRecovering();
        health.SetAnimationTrigger("Recover");
        yield return new WaitForSeconds(1f);
        health.lives--;
        health.SetHealth(health.TotalMaxHealth / 2);
        health.ChangeState(health.AliveState);
    }
}

public class PlayerDeadState : PlayerLifeState
{
    public PlayerDeadState(PlayerHealth health) : base(health) { }

    public override void Enter()
    {
        // game over start defeat screen
        health.NotifyDied();
        health.SetAnimationTrigger("Death");
    }
}
