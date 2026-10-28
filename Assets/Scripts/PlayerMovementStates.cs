public abstract class PlayerMovementState
{
    protected readonly PlayerMovement movement;

    protected PlayerMovementState(PlayerMovement movement)
    {
        this.movement = movement;
    }

    public virtual void Enter() { }
    public virtual void Tick() { }
}

public class PlayerMoveState : PlayerMovementState
{
    public PlayerMoveState(PlayerMovement movement) : base(movement) { }

    public override void Tick()
    {
        movement.Run();

        if (movement.TouchingClimbable)
        {
            movement.ChangeState(movement.ClimbState);
            movement.Climb();
            return;
        }

        movement.ResetGravity();
    }
}

public class PlayerClimbState : PlayerMovementState
{
    public PlayerClimbState(PlayerMovement movement) : base(movement) { }

    public override void Tick()
    {
        movement.Run();

        if (!movement.TouchingClimbable)
        {
            movement.ChangeState(movement.MoveState);
            movement.ResetGravity();
            return;
        }

        movement.Climb();
    }
}

public class PlayerDashState : PlayerMovementState
{
    public PlayerDashState(PlayerMovement movement) : base(movement) { }

    public override void Enter()
    {
        movement.StartCoroutine(movement.Dash());
    }
}
