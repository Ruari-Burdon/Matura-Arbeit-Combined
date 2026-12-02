using UnityEngine;
// adds sounds for enemy relevant legendary upgrades
[RequireComponent(typeof(Enemy))]
public class EnemySFX : MonoBehaviour
{
    [SerializeField] AudioClip critSound;
    [SerializeField] AudioClip poisonSound;
    [SerializeField] AudioClip knockbackSound;
    [SerializeField] AudioClip wallSlamSound;
    Enemy enemy;
    EnemyKnockback knockback;
    AudioSource audioSource;
    bool isPoisoned = false;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
        knockback = GetComponent<EnemyKnockback>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        enemy.Hit += HandleHit;
        enemy.PoisonChanged += HandlePoisonChanged;
        if (knockback != null)
        {
            knockback.KnockbackStarted += HandleKnockbackStarted;
            knockback.WallSlammed += HandleWallSlammed;
        }
    }

    void OnDisable()
    {
        enemy.Hit -= HandleHit;
        enemy.PoisonChanged -= HandlePoisonChanged;
        if (knockback != null)
        {
            knockback.KnockbackStarted -= HandleKnockbackStarted;
            knockback.WallSlammed -= HandleWallSlammed;
        }
    }

    void HandleHit(EnemyHitInfo info)
    {
        if (info.isCrit) Play(critSound);
    }

    void HandlePoisonChanged(bool poisoned)
    {
        // only play on start (not every refresh)
        if (poisoned && !isPoisoned) Play(poisonSound);
        isPoisoned = poisoned;
    }

    void HandleKnockbackStarted(Vector2 direction)
    {
        Play(knockbackSound);
    }

    void HandleWallSlammed(Vector2 direction)
    {
        Play(wallSlamSound);
    }

    void Play(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip);
    }
}