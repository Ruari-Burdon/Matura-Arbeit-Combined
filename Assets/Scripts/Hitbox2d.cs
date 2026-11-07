using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Hitbox2D : MonoBehaviour
{
    [SerializeField] float maxActiveTime = 0.4f;
    Coroutine autoOff;
    public bool canHit = false;

    public event System.Action<Enemy> EnemyHit;

    ChainLightningAbility chainLightning;
    HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();
    Collider2D myCollider2D;
    HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    void Start()
    {
        chainLightning = GetComponentInParent<ChainLightningAbility>();
    }

    void Awake()
    {
        myCollider2D = GetComponent<Collider2D>();
        myCollider2D.enabled = false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!canHit) return;
        if (!other.CompareTag("Enemy")) return;

        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy == null || hitEnemies.Contains(enemy)) return;

        hitEnemies.Add(enemy);
        enemy.OnHit(chainLightning.playerDamage);
        EnemyHit?.Invoke(enemy);
        Debug.Log("Hit " + other.name);
    }

    public void EnableHitbox()
    {
        Debug.Log("Hitbox On");

        hitEnemies.Clear();
        canHit = true;
        myCollider2D.enabled = false;
        myCollider2D.enabled = true;
        if (autoOff != null) StopCoroutine(autoOff);
        autoOff = StartCoroutine(AutoDisable());
    }

    public void DisableHitbox()
    {
        Debug.Log("Hitbox Off");

        canHit = false;
        myCollider2D.enabled = false;
        if (autoOff != null)
        {
            StopCoroutine(autoOff);
            autoOff = null;
        }
    }

    IEnumerator AutoDisable()
    {
        yield return new WaitForSeconds(maxActiveTime);
        autoOff = null;
        DisableHitbox();
    }
}