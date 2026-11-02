using UnityEngine;

public class ShatterImpact : MonoBehaviour, IProjectileImpact
{
    [SerializeField] ParticleSystem debris;

    public void OnImpact(bool hitWall)
    {
        if (debris != null) Instantiate(debris, transform.position, Quaternion.identity);
    }
}