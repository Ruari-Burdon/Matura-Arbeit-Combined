using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    SpriteRenderer sr;
    Color originalColor;
    public int damage = 10;
    float enemyHealth = 100;

    Rigidbody2D myRigidbody;
    BoxCollider2D boxCollider2D;
    Animator myAnimator;
    EnemyKnockback knockback;

    public bool IsAlive { get; private set; } = true;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        knockback = GetComponent<EnemyKnockback>();
    }

    public void OnHit(int playerDamage, bool fromThorns = false)
    {
        if (!IsAlive) return;
        StartCoroutine(Flash(playerDamage));

        if (!fromThorns && knockback != null && knockback.CanBeKnockedBack && Random.value <= 0.25f)
        {
            knockback.TriggerKnockback();
        }
    }

    IEnumerator Flash(int playerDamage)
    {
        enemyHealth -= playerDamage;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;

        if (enemyHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (!IsAlive) return;

        IsAlive = false;
        knockback?.CancelKnockback();

        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.bodyType = RigidbodyType2D.Kinematic;
        boxCollider2D.enabled = false;

        myAnimator.SetTrigger("Death");
    }
}