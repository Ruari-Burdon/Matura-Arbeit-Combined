using UnityEngine;
// Shockwave moves across floor crumbles and hits player
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Shockwave : MonoBehaviour
{
    
    [Header("Movement")]
    [SerializeField] float speed = 7f;
    [SerializeField] float maxDistance = 8f;
    [SerializeField] LayerMask groundLayers;
    [SerializeField] float wallCheckDistance = 0.2f;
    [SerializeField] float groundCheckDistance = 0.3f;

    [Header("Damage")]
    [SerializeField] int damage = 15;
    [SerializeField] float stepTolerance = 0.5f;

    [Header("Crumbling")]
    [SerializeField] Sprite[] crumbleFrames;
    [SerializeField] Vector2 colliderScale = new Vector2(0.8f, 0.9f);

    // used for shockwave VFX and SFX
    public event System.Action Despawning;
    public event System.Action<int> FrameChanged;

    SpriteRenderer sr;
    BoxCollider2D box;
    Vector2 direction;
    float travelled;
    bool hasHit;
    bool despawned;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();
    }

    public void Launch(Vector2 dir)
    {
        direction = dir.normalized;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction.x);
        transform.localScale = scale;
        SnapToGround();
        UpdateFrame();
    }

    void Update()
    {
        if (despawned) return;

        float step = speed * Time.deltaTime;

        // wall check (a little above ground avoid tiny bumps)
        Vector2 wallOrigin = (Vector2)transform.position + Vector2.up * (stepTolerance + 0.05f);
        RaycastHit2D wallHit = Physics2D.Raycast(wallOrigin, direction, wallCheckDistance + step, groundLayers);
        bool wallAhead = wallHit.collider != null;
        // ground check to stop at edges
        Vector2 ahead = (Vector2)transform.position + direction * (wallCheckDistance + step);
        RaycastHit2D groundHit = Physics2D.Raycast(ahead + Vector2.up * stepTolerance, Vector2.down,stepTolerance * 2f, groundLayers);

        if (wallAhead || groundHit.collider == null)
        {
            Despawn();
            return;
        }

        // stays on ground
        transform.position = new Vector3(transform.position.x + direction.x * step,groundHit.point.y, transform.position.z);
        travelled += step;

        UpdateFrame();
        if (travelled >= maxDistance) Despawn();
    }
    void UpdateFrame()
    {
        if (crumbleFrames == null || crumbleFrames.Length == 0) return;

        // crumbles while traveling
        float progress = Mathf.Clamp01(travelled / maxDistance);
        int index = Mathf.Min((int)(progress * crumbleFrames.Length), crumbleFrames.Length - 1);

        if (sr.sprite == crumbleFrames[index]) return;
        sr.sprite = crumbleFrames[index];
        MatchColliderToSprite();
        FrameChanged?.Invoke(index);
    }

    void MatchColliderToSprite()
    {
        Bounds b = sr.sprite.bounds;
        box.size = new Vector2(b.size.x * colliderScale.x, b.size.y * colliderScale.y);
        box.offset = new Vector2(b.center.x, b.min.y + box.size.y * 0.5f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || despawned) return;
        if (!other.CompareTag("Player")) return;

        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player == null) return;

        hasHit = true;
        // can't be blocked only jumped
        player.TakeUnblockableHit(damage);
    }
    void SnapToGround()
    {
        RaycastHit2D hit = Physics2D.Raycast((Vector2)transform.position + Vector2.up, Vector2.down, 3f, groundLayers);
        if (hit.collider != null)
            transform.position = new Vector3(transform.position.x, hit.point.y, transform.position.z);
    }

    void Despawn()
    {
        
        if (despawned) return;
        despawned = true;
        Despawning?.Invoke();
        Destroy(gameObject);
    }
}