using UnityEngine;

// Observer: listens to its own bullet's events
// Strategy: the trail and the stuck bullet go through VFX
[RequireComponent(typeof(Bullet))]
public class BulletVFX : MonoBehaviour, IVFXEffect
{
    [Header("Trail")]
    [SerializeField] ParticleToggle trail;
    [SerializeField] float trailFadeTime = 0.5f;

    [Header("Stuck in wall")]
    [SerializeField] SpriteRenderer bulletSprite;
    [SerializeField] float stuckDuration = 3f;
    [SerializeField] float stuckFadeTime = 0.5f;
    [SerializeField] float embedDepth = 0.1f;
    [SerializeField] int stuckOrderInLayer = -1;

    Bullet bullet;

    void Awake()
    {
        bullet = GetComponent<Bullet>();
    }

    void OnEnable()
    {
        bullet.HitWall += HandleHitWall;
        bullet.Despawning += HandleDespawning;
    }

    void OnDisable()
    {
        bullet.HitWall -= HandleHitWall;
        bullet.Despawning -= HandleDespawning;
    }

    void Start()
    {
        VFX.SetActive(trail, true);
    }

    void HandleHitWall()
    {
        VFX.Play(this);
    }

    // IVFXEffect: leave a purely visual copy stuck in the wall
    public void Play()
    {
        if (bulletSprite == null) return;

        GameObject stuck = new GameObject("Stuck " + name);
        Vector3 position = bulletSprite.transform.position + (Vector3)bullet.Direction * embedDepth;
        stuck.transform.SetPositionAndRotation(position, bulletSprite.transform.rotation);
        stuck.transform.localScale = bulletSprite.transform.lossyScale;

        SpriteRenderer sr = stuck.AddComponent<SpriteRenderer>();
        sr.sprite = bulletSprite.sprite;
        sr.sharedMaterial = bulletSprite.sharedMaterial;
        sr.color = bulletSprite.color;
        sr.sortingLayerID = bulletSprite.sortingLayerID;
        sr.sortingOrder = stuckOrderInLayer;

        stuck.AddComponent<FadeAndDestroy>().Begin(stuckDuration, stuckFadeTime);
    }

    void HandleDespawning()
    {
        if (VFX.IsMissing(trail)) return;

        VFX.SetActive(trail, false);
        trail.transform.SetParent(null);
        Destroy(trail.gameObject, trailFadeTime);
    }
}