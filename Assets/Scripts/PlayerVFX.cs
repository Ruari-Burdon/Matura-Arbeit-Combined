using System.Collections;
using UnityEngine;

// all player VFX
[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerVFX : MonoBehaviour
{
    [Header("Hit")]
    [SerializeField] ParticleSystem hitParticles;
    [SerializeField] Vector3 hitOffset = new Vector3(0f, 0.5f, 0f);

    [Header("Movement")]
    [SerializeField] ParticleSystem dustParticles;
    [SerializeField] Vector3 footOffset = Vector3.zero;
    [SerializeField] ParticleSystem landingDust;
    [SerializeField] Vector3 landingOffset = Vector3.zero;
    [SerializeField] ParticleSystem dashParticles;
    [SerializeField] float dashParticleInterval = 0.04f;

    [Header("Block")]
    [SerializeField] ParticleSystem blockSparks;
    [SerializeField] Vector3 blockOffset = new Vector3(0.4f, 0.5f, 0f);

    [Header("Upgrades")]
    [SerializeField] ParticleSystem upgradeParticles;

    [Header("Legendaries")]
    [SerializeField] ParticleSystem airJumpParticles;
    [SerializeField] ParticleSystem reviveParticles;
    [SerializeField] ParticleSystem lifestealParticles;
    [SerializeField] ParticleSystem aegisBlockSparks;
    [SerializeField] ParticleToggle aegisRing;

    PlayerHealth health;
    PlayerMovement movement;
    PlayerLifesteal lifesteal;
    PlayerBlockAttack blockAttack;
    UpgradeManager upgrades;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        movement = GetComponent<PlayerMovement>();
        lifesteal = GetComponent<PlayerLifesteal>();
        blockAttack = GetComponent<PlayerBlockAttack>();
    }

    void OnEnable()
    {
        health.Damaged += HandleDamaged;
        health.BlockedFrom += HandleBlocked;
        health.Recovering += HandleRecovering;

        movement.Footstep += HandleFootstep;
        movement.Landed += HandleLanded;
        movement.DashStarted += HandleDashStarted;
        movement.AirJumped += HandleAirJumped;

        if (lifesteal != null) lifesteal.Lifestolen += HandleLifestolen;
        if (blockAttack != null) blockAttack.GuardChanged += HandleGuardChanged;
    }

    void OnDisable()
    {
        health.Damaged -= HandleDamaged;
        health.BlockedFrom -= HandleBlocked;
        health.Recovering -= HandleRecovering;

        movement.Footstep -= HandleFootstep;
        movement.Landed -= HandleLanded;
        movement.DashStarted -= HandleDashStarted;
        movement.AirJumped -= HandleAirJumped;

        if (lifesteal != null) lifesteal.Lifestolen -= HandleLifestolen;
        if (blockAttack != null) blockAttack.GuardChanged -= HandleGuardChanged;
    }
    void Start()
    {
        upgrades = UpgradeManager.Instance;
        if (upgrades != null) upgrades.UpgradeAdded += HandleUpgradeAdded;
    }

    void OnDestroy()
    {
        if (upgrades != null) upgrades.UpgradeAdded -= HandleUpgradeAdded;
    }

    void HandleDamaged()
    {
        VFX.Spawn(hitParticles, transform.position + hitOffset);
    }

    void HandleRecovering()
    {
        VFX.Spawn(reviveParticles, transform.position + hitOffset);
    }

    void HandleLifestolen()
    {
        VFX.Spawn(lifestealParticles, transform.position + hitOffset);
    }


    void HandleFootstep()
    {
        VFX.Spawn(dustParticles, transform.position + footOffset);
    }

    void HandleLanded()
    {
        VFX.Spawn(landingDust, transform.position + landingOffset);
    }

    void HandleAirJumped()
    {
        VFX.Spawn(airJumpParticles, transform.position + footOffset);
    }

    void HandleDashStarted()
    {
        StartCoroutine(DashTrail());
    }

    IEnumerator DashTrail()
    {
        // repeat until dash ends
        while (movement.IsDashing)
        {
            VFX.Spawn(dashParticles, transform.position + footOffset);
            yield return new WaitForSeconds(dashParticleInterval);
        }
    }


    void HandleGuardChanged(bool guarding)
    {
        // Athena legendary ring only while guarding
        VFX.SetActive(aegisRing, guarding && blockAttack.IsOmnidirectional);
    }

    void HandleBlocked(Vector2? source)
    {
        // sparks in direction of attack
        float side = movement.FacingDirection;
        if (source.HasValue && Mathf.Abs(source.Value.x - transform.position.x) > 0.01f)
            side = Mathf.Sign(source.Value.x - transform.position.x);

        Quaternion rotation = side < 0 ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;

        if (blockAttack != null && blockAttack.IsOmnidirectional)
        {
            VFX.Spawn(aegisBlockSparks, transform.position + hitOffset, rotation);
            return;
        }

        Vector3 offset = new Vector3(blockOffset.x * side, blockOffset.y, 0f);
        VFX.Spawn(blockSparks, transform.position + offset, rotation);
    }

    void HandleUpgradeAdded(UpgradeData upgrade)
    {
        VFX.Spawn(upgradeParticles, transform.position + hitOffset);
    }
}