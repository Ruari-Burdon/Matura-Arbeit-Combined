using UnityEngine;

// Strategy: only attacks from facing side blocked
public interface IBlockStrategy
{
    bool Blocks(Vector2 playerPosition, int facingDirection, Vector2? sourcePosition);
}

public class DirectionalBlock : IBlockStrategy
{
    public bool Blocks(Vector2 playerPosition, int facingDirection, Vector2? sourcePosition)
    {
        // failsafe (block if direction not defined)
        if (sourcePosition == null) return true;

        // blocks only from player facing direction
        bool attackFromRight = sourcePosition.Value.x > playerPosition.x;
        bool facingRight = facingDirection > 0;
        return attackFromRight == facingRight;
    }
}

// Athena legendary blocks all sides
public class OmnidirectionalBlock : IBlockStrategy
{
    public bool Blocks(Vector2 playerPosition, int facingDirection, Vector2? sourcePosition)
    {
        return true;
    }
}
