using UnityEngine;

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
    [SerializeField] AudioClip reviveSound;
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
    }

    public void PlayFootstep()
    {
        if (footstepSounds.Length == 0) return;
        Play(footstepSounds[Random.Range(0, footstepSounds.Length)], footstepVolume);
    }
    public void PlayAttack() { Play(attackSound); }
    public void PlayRevive() { Play(reviveSound); }
    public void PlayLand() { Play(landSound); }
    public void PlayJump() { Play(jumpSound); }
    public void PlayDash() { Play(dashSound); }
    public void PlayHurt() { Play(hurtSound); }
    public void PlayDeath() { Play(deathSound); }
    public void PlayBlock() 
    { 
        Play(blockSound, blockVolume); 
    }

    void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        audioSource.pitch = Random.Range(0.8f, 1.2f);
        audioSource.PlayOneShot(clip, volume);
    }
}
