using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour, IVFXEffect
{
    [SerializeField] CinemachineImpulseSource impulseSource;
    [SerializeField] float hitForce = 1f;
    [SerializeField] float critForce = 2.5f;
    [SerializeField] float minTimeBetweenShakes = 0.05f;

    float nextForce;
    float lastShakeTime = -1f;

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
        if (info.fromThorns) return;
        nextForce = info.isCrit ? critForce : hitForce;
        VFX.Play(this);
    }

    public void Play()
    {
        if (Time.unscaledTime - lastShakeTime < minTimeBetweenShakes) return;
        lastShakeTime = Time.unscaledTime;
        impulseSource.GenerateImpulseWithForce(nextForce);
    }
}