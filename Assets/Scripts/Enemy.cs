using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    SpriteRenderer sr;
    Color originalColor;
    public int damage = 10;
    [SerializeField] int enemyHealth = 100;
    [SerializeField] private string enemyID;

    [SerializeField] string corpseLayerName = "Corpses";
    Rigidbody2D myRigidbody;
    BoxCollider2D boxCollider2D;
    Animator myAnimator;
    EnemyKnockback knockback;

    [SerializeField] AudioClip hitSound;
    [SerializeField] AudioClip deathSound;
    [SerializeField] AudioClip[] moveSound;
    [SerializeField] AudioClip attackSound;
    [SerializeField] float footstepVolume = 0.5f;
    AudioSource audioSource;

    public string GetID() 
    
    {
        return enemyID; 
    }
    public int GetHealth()
    {
        return enemyHealth;
    }
    public void SetHealth(int value)

    {
        enemyHealth = value;
    }

    public bool IsAlive { get; private set; } = true;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        knockback = GetComponent<EnemyKnockback>();
        audioSource = GetComponent<AudioSource>();
    }

    void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null || audioSource == null) return;
        audioSource.pitch = Random.Range(0.8f, 1.2f);
        audioSource.PlayOneShot(clip, volume);
    }

    public void PlayFootstep()
    {
        if (moveSound.Length == 0) return;
        PlaySound(moveSound[Random.Range(0, moveSound.Length)], footstepVolume);
    }

    public void PlayAttackSound()
    {
        PlaySound(attackSound);
    }
    public void OnHit(int playerDamage, bool fromThorns = false)
    {
        if (!IsAlive) return;
        PlaySound(hitSound);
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

    public void Die(bool instant = false)
    {
        if (!IsAlive) return;

        IsAlive = false;
        SaveSystem saveSystem = FindFirstObjectByType<SaveSystem>();
        if (saveSystem != null) saveSystem.AddDeadEnemy(enemyID);
        knockback?.CancelKnockback();
        

        myRigidbody.linearVelocity = Vector2.zero;
        int layerIndex = LayerMask.NameToLayer(corpseLayerName);
        if (layerIndex != -1)
        {
            gameObject.layer = layerIndex;
        }
        else
        {
            Debug.LogWarning("Layer '" + corpseLayerName + "' not found");
        }
        myAnimator.SetTrigger("Death");
        if (instant)
        {
            myAnimator.Update(0f);
            AnimatorStateInfo state = myAnimator.IsInTransition(0)
                ? myAnimator.GetNextAnimatorStateInfo(0)
                : myAnimator.GetCurrentAnimatorStateInfo(0);
            myAnimator.Play(state.fullPathHash, 0, 1f);
        }
        if (!instant) PlaySound(deathSound);

    }
}