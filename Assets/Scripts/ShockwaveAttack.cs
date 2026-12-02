using UnityEngine;
// golem spawn 2 shockwaves 1 in each direction
public class ShockwaveAttack : MonoBehaviour
{
    [SerializeField] Shockwave shockwavePrefab;
    [SerializeField] Vector2 spawnOffset = Vector2.zero;
    [SerializeField] ParticleSystem slamBurst;
    [SerializeField] AudioClip slamSound;
    AudioSource audioSource;
    Collider2D body;

    Enemy enemy;

    void Awake()
    {
        body = GetComponent<Collider2D>();
        enemy = GetComponent<Enemy>();
        audioSource = GetComponent<AudioSource>();
    }

    // called by animation
    public void SpawnShockwaves()
    {
        if (enemy != null && !enemy.IsAlive) return;
        Vector3 pos = transform.position + (Vector3)spawnOffset;
        // spawn at golems feet
        if (body != null) pos.y = body.bounds.min.y + 0.05f;
        VFX.Spawn(slamBurst, pos);
        if (slamSound != null && audioSource != null) audioSource.PlayOneShot(slamSound);
        Instantiate(shockwavePrefab, pos, Quaternion.identity).Launch(Vector2.right);
        Instantiate(shockwavePrefab, pos, Quaternion.identity).Launch(Vector2.left);
    }
}