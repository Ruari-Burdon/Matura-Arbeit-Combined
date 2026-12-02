using UnityEngine;

// Arrows copy of sprite stays stuck in wall before fade
[RequireComponent(typeof(Bullet))]
public class StuckInWallImpact : MonoBehaviour, IProjectileImpact
{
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

    public void OnImpact(bool hitWall)
    {
        if (!hitWall || bulletSprite == null) return;

        GameObject stuck = new GameObject("Stuck " + name);
        // moved slightly into wall (aesthetic)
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
}