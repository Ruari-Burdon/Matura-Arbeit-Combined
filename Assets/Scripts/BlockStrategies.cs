using UnityEngine;

public interface IBlockStrategy
{
    bool Blocks(Vector2 playerPosition, int facingDirection, Vector2? sourcePosition);
}

public class DirectionalBlock : IBlockStrategy
{
    public bool Blocks(Vector2 playerPosition, int facingDirection, Vector2? sourcePosition)
    {
        if (sourcePosition == null) return true;

        bool attackFromRight = sourcePosition.Value.x > playerPosition.x;
        bool facingRight = facingDirection > 0;
        return attackFromRight == facingRight;
    }
}

public class OmnidirectionalBlock : IBlockStrategy
{
    public bool Blocks(Vector2 playerPosition, int facingDirection, Vector2? sourcePosition)
    {
        return true;
    }
}
