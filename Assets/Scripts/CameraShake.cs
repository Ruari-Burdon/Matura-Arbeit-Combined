using UnityEngine;
using Unity.Cinemachine;

// camera shake on hits gets stronger with crits
public class CameraShake : MonoBehaviour, IVFXEffect
{
    [SerializeField] CinemachineImpulseSource impulseSource;
    [SerializeField] float hitForce = 1f;
    [SerializeField] float critForce = 2.5f;

    float nextForce;

    void OnEnable()
    {
        Enemy.AnyHit += HandleEnemyHit;
    }

    void OnDisable()
    {
        Enemy.AnyHit -= HandleEnemyHit;
    }

    void HandleEnemyHit(EnemyHitInfo info)
    {
        // stops removed thorns ability making camera shake
        if (info.fromThorns) return;
        nextForce = info.isCrit ? critForce : hitForce;
        VFX.Play(this);
    }

    public void Play()
    {
        impulseSource.GenerateImpulseWithForce(nextForce);
    }
}