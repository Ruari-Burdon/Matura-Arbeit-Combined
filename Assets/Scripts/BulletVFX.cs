using UnityEngine;

// trail and impact effects for projectiles
[RequireComponent(typeof(Bullet))]
public class BulletVFX : MonoBehaviour, IVFXEffect
{
    [SerializeField] ParticleToggle trail;
    [SerializeField] float trailFadeTime = 0.5f;

    Bullet bullet;
    IProjectileImpact impact;
    bool lastHitWall;

    void Awake()
    {
        bullet = GetComponent<Bullet>();
        impact = GetComponent<IProjectileImpact>();
    }

    void OnEnable()
    {
        bullet.Impacted += HandleImpacted;
        bullet.Despawning += HandleDespawning;
    }

    void OnDisable()
    {
        bullet.Impacted -= HandleImpacted;
        bullet.Despawning -= HandleDespawning;
    }

    void Start()
    {
        VFX.SetActive(trail, true);
    }

    void HandleImpacted(bool hitWall)
    {
        lastHitWall = hitWall;
        VFX.Play(this);
    }
    public void Play()
    {
        if (impact != null) impact.OnImpact(lastHitWall);
    }

    void HandleDespawning()
    {
        if (VFX.IsMissing(trail)) return;

        VFX.SetActive(trail, false);
        // let trail fade out after bullet gone
        trail.transform.SetParent(null);
        Destroy(trail.gameObject, trailFadeTime);
    }
}