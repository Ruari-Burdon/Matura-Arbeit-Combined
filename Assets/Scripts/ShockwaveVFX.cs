using UnityEngine;
// Shockwave VFX
[RequireComponent(typeof(Shockwave))]
public class ShockwaveVFX : MonoBehaviour
{
    [SerializeField] ParticleToggle dustTrail;
    [SerializeField] ParticleSystem crumbleBurst;
    [SerializeField] ParticleSystem finalBurst;
    [SerializeField] float trailFadeTime = 0.6f;

    Shockwave shockwave;

    void Awake()
    {
        shockwave = GetComponent<Shockwave>();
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
        VFX.SetActive(dustTrail, true);
    }

    void HandleFrameChanged(int frame)
    {
        if (frame == 0) return;
        VFX.Spawn(crumbleBurst, transform.position);
    }

    void HandleDespawning()
    {
        VFX.Spawn(finalBurst, transform.position);

        if (VFX.IsMissing(dustTrail)) return;
        VFX.SetActive(dustTrail, false);
        // detach trail for fadeout
        dustTrail.transform.SetParent(null);
        Destroy(dustTrail.gameObject, trailFadeTime);
    }
}