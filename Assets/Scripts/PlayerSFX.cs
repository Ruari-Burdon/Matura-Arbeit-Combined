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

    AudioSource audioSource;

    void Awake() { audioSource = GetComponent<AudioSource>(); }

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
    public void PlayBlock() { Play(blockSound); }

    void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        audioSource.pitch = Random.Range(0.8f, 1.2f);
        audioSource.PlayOneShot(clip, volume);
    }
}