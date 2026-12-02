using UnityEngine;
using System.Collections;

// VFX caused by player on enemy
[RequireComponent(typeof(Enemy))]
public class EnemyVFX : MonoBehaviour
{
    [SerializeField] ParticleSystem hitParticles;
    [SerializeField] ParticleSystem critParticles;
    [SerializeField] ParticleSystem deathParticles;
    [SerializeField] ParticleToggle poisonStream;
    [SerializeField] Vector3 hitOffset = new Vector3(0f, 0.5f, 0f);
    [SerializeField] ParticleSystem waterJet;
    [SerializeField] ParticleSystem wallSplash;
    [SerializeField] ParticleToggle waterTrail;
    [SerializeField] float trailLinger = 0.3f;
    Coroutine trailOffRoutine;
    EnemyKnockback knockback;
    Enemy enemy;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
        knockback = GetComponent<EnemyKnockback>();
    }

    void OnEnable()
    {
        enemy.Hit += HandleHit;
        enemy.Died += HandleDied;
        enemy.PoisonChanged += HandlePoisonChanged;
        if (knockback != null)
        {
            knockback.KnockbackStarted += HandleKnockbackStarted;
            knockback.KnockbackEnded += HandleKnockbackEnded;
            knockback.WallSlammed += HandleWallSlammed;
        }

    }

    void OnDisable()
    {
        enemy.Hit -= HandleHit;
        enemy.Died -= HandleDied;
        enemy.PoisonChanged -= HandlePoisonChanged;
        if (knockback != null)
        {
            knockback.KnockbackStarted -= HandleKnockbackStarted;
            knockback.KnockbackEnded -= HandleKnockbackEnded;
            knockback.WallSlammed -= HandleWallSlammed;
        }

    }

    void HandleHit(EnemyHitInfo info)
    {
        VFX.Spawn(hitParticles, transform.position + hitOffset);
        if (info.isCrit) VFX.Spawn(critParticles, transform.position + hitOffset);
    }

    void HandleDied(bool instant)
    {
        // no effects for already dead enemies when loaded save
        if (instant) return;
        VFX.Spawn(deathParticles, transform.position + hitOffset);
    }

    void HandlePoisonChanged(bool poisoned)
    {
        VFX.SetActive(poisonStream, poisoned);
    }

    void HandleKnockbackStarted(Vector2 direction)
    {
        if (trailOffRoutine != null) StopCoroutine(trailOffRoutine);
        VFX.Spawn(waterJet, transform.position + hitOffset, PointTowards(direction));
        VFX.SetActive(waterTrail, true);
    }

    void HandleKnockbackEnded()
    {
        trailOffRoutine = StartCoroutine(TrailOffAfterDelay());
    }
    IEnumerator TrailOffAfterDelay()
    {
        // show water trail a bit after knockback ends
        yield return new WaitForSeconds(trailLinger);
        VFX.SetActive(waterTrail, false);
        trailOffRoutine = null;
    }

    void HandleWallSlammed(Vector2 direction)
    {
        // make wallslam VFX go away from wall
        VFX.Spawn(wallSplash, transform.position + hitOffset, PointTowards(-direction));
    }

    static Quaternion PointTowards(Vector2 direction)
    {
        return Quaternion.Euler(0f, 0f, direction.x >= 0f ? 0f : 180f);
    }
}