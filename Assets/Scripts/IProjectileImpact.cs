using UnityEngine;
// decide if projectile shatter or stick if hit wall
public interface IProjectileImpact
{
    void OnImpact(bool hitWall);
}