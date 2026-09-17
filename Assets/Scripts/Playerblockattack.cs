using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBlockAttack : MonoBehaviour
{
    Animator myAnimator;
    Hitbox2D hitbox2D;
    PlayerHealth playerHealth;

    public bool isBlocking = false;
    int wasBlocking = 0;

    void Start()
    {
        myAnimator = GetComponentInChildren<Animator>();
        hitbox2D = GetComponentInChildren<Hitbox2D>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void OnBlock(InputValue value)
    {
        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;

        isBlocking = value.isPressed;
        myAnimator.SetBool("IsBlocking", isBlocking);
        hitbox2D.canHit = !isBlocking;
    }

    void OnAttack()
    {
        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        if (isBlocking) wasBlocking = 1;
        isBlocking = false;

        myAnimator.SetTrigger("Attack");
        yield return new WaitForSeconds(0.8f);

        if (wasBlocking == 1) isBlocking = true;
        wasBlocking = 0;
    }

    public void EnableHitbox() => hitbox2D.EnableHitbox();
    public void DisableHitbox() => hitbox2D.DisableHitbox();
}