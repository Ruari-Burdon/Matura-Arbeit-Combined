using UnityEngine;

// All player SFX
[RequireComponent(typeof(AudioSource))]
public class PlayerSFX : MonoBehaviour
{
    [SerializeField] AudioClip[] footstepSounds;
    [SerializeField] AudioClip attackSound;
    [SerializeField] AudioClip jumpSound;
    [SerializeField] AudioClip dashSound;
    [SerializeField] AudioClip hurtSound;
    [SerializeField] AudioClip deathSound;
    [SerializeField] AudioClip blockSound;
    [SerializeField] AudioClip landSound;

    [Header("Legendaries")]
    [SerializeField] AudioClip airJumpSound;
    [SerializeField] AudioClip lifestealSound;
    [SerializeField] AudioClip aegisGuardSound; 
    [SerializeField] AudioClip aegisBlockSound;  
    [SerializeField] AudioClip reviveSound;
    [SerializeField] float lifestealVolume = 0.5f;

    PlayerLifesteal lifesteal;
    PlayerBlockAttack blockAttack;
    [SerializeField] float footstepVolume = 0.5f;
    [SerializeField] float blockVolume = 0.5f;

    AudioSource audioSource;
    PlayerHealth playerHealth;
    PlayerMovement playerMovement;

    void Awake() { audioSource = GetComponent<AudioSource>(); }

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerMovement = GetComponent<PlayerMovement>();
        lifesteal = GetComponent<PlayerLifesteal>();
        blockAttack = GetComponent<PlayerBlockAttack>();

        if (playerHealth != null)
        {
            playerHealth.Damaged += PlayHurt;
            playerHealth.Blocked += PlayBlock;
            playerHealth.Downed += PlayDeath;
            playerHealth.Recovering += PlayRevive;
        }

        if (playerMovement != null)
        {
            playerMovement.Jumped += PlayJump;
            playerMovement.DashStarted += PlayDash;
            playerMovement.Footstep += PlayFootstep;
            playerMovement.Landed += PlayLand;
        }
        if (lifesteal != null) lifesteal.Lifestolen += PlayLifesteal;
        if (blockAttack != null) blockAttack.GuardChanged += OnGuardChanged;
        if (playerMovement != null) playerMovement.AirJumped += PlayAirJump;
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Damaged -= PlayHurt;
            playerHealth.Blocked -= PlayBlock;
            playerHealth.Downed -= PlayDeath;
            playerHealth.Recovering -= PlayRevive;
        }

        if (playerMovement != null)
        {
            playerMovement.Jumped -= PlayJump;
            playerMovement.DashStarted -= PlayDash;
            playerMovement.Footstep -= PlayFootstep;
            playerMovement.Landed -= PlayLand;
        }
        if (lifesteal != null) lifesteal.Lifestolen -= PlayLifesteal;
        if (blockAttack != null) blockAttack.GuardChanged -= OnGuardChanged;
        if (playerMovement != null) playerMovement.AirJumped -= PlayAirJump;
    }

    public void PlayFootstep()
    {
        if (footstepSounds.Length == 0) return;
        Play(footstepSounds[Random.Range(0, footstepSounds.Length)], footstepVolume);
    }
    // Attack called by animation
    public void PlayAttack() { Play(attackSound); }
    public void PlayRevive() { Play(reviveSound); }
    public void PlayLand() { Play(landSound); }
    public void PlayJump() { Play(jumpSound); }
    public void PlayDash() { Play(dashSound); }
    public void PlayHurt() { Play(hurtSound); }
    public void PlayDeath() { Play(deathSound); }
    public void PlayBlock()
    {
        // new sound with Athena legendary
        bool aegis = blockAttack != null && blockAttack.IsOmnidirectional && aegisBlockSound != null;
        Play(aegis ? aegisBlockSound : blockSound);
    }
    void PlayAirJump() { Play(airJumpSound); }

    void PlayLifesteal() { Play(lifestealSound, lifestealVolume); }

    void OnGuardChanged(bool guarding)
    {
        if (guarding && blockAttack.IsOmnidirectional) Play(aegisGuardSound);
    }

    void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        // randomised pitch (for variation)
        audioSource.pitch = Random.Range(0.8f, 1.2f);
        audioSource.PlayOneShot(clip, volume);
    }
}
