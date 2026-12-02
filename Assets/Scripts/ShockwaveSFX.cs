using UnityEngine;
// SHockwave sounds
[RequireComponent(typeof(Shockwave))]
[RequireComponent(typeof(AudioSource))]
public class ShockwaveSFX : MonoBehaviour
{
    [SerializeField] AudioClip rollLoop;
    [SerializeField] AudioClip crackSound;
    [SerializeField] AudioClip finalCrumbleSound;
    [SerializeField] float rollVolume = 0.4f;
    [SerializeField] float crackVolume = 0.4f;
    [SerializeField] float finalCrumbleVolume = 0.6f;
    Shockwave shockwave;
    AudioSource audioSource;

    void Awake()
    {
        shockwave = GetComponent<Shockwave>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        shockwave.FrameChanged += HandleFrameChanged;
        shockwave.Despawning += HandleDespawning;
    }

    void OnDisable()
    {
        shockwave.FrameChanged -= HandleFrameChanged;
        shockwave.Despawning -= HandleDespawning;
    }

    void Start()
    {
        if (rollLoop == null) return;
        audioSource.clip = rollLoop;
        audioSource.loop = true;
        audioSource.volume = rollVolume;
        audioSource.Play();
    }

    void HandleFrameChanged(int frame)
    {
        // no sound first frame
        if (frame == 0) return;
        PlayAtListener(crackSound, crackVolume);
    }

    void HandleDespawning()
    {
        PlayAtListener(finalCrumbleSound, finalCrumbleVolume);
    }

    void PlayAtListener(AudioClip clip, float volume)
    {
        // prevent soundcutoff when shockwave destroyed
        if (clip == null || Camera.main == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }
}