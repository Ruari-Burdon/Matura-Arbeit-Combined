using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBlockAttack : MonoBehaviour
{
    Animator myAnimator;
    Hitbox2D hitbox2D;
    PlayerHealth playerHealth;
    PlayerMovement playerMovement;
    UpgradeManager upgradeManager;
    IBlockStrategy blockStrategy = new DirectionalBlock();

    public bool isBlocking = false;
    public bool canAttack = true;
    int wasBlocking = 0;

    [SerializeField] bool omnidirectionalBlock = false;

    [SerializeField] bool requireStationaryBlock = true;

    // Observer: announces when the player starts or stops actually guarding
    public bool IsGuarding { get; private set; }
    public event System.Action<bool> GuardChanged;

    public bool IsOmnidirectional => blockStrategy is OmnidirectionalBlock;

    void Start()
    {
        myAnimator = GetComponentInChildren<Animator>();
        hitbox2D = GetComponentInChildren<Hitbox2D>();
        playerHealth = GetComponent<PlayerHealth>();
        playerMovement = GetComponent<PlayerMovement>();

        upgradeManager = UpgradeManager.Instance;
        if (upgradeManager != null) upgradeManager.UpgradesChanged += ChooseBlockStrategy;
        ChooseBlockStrategy();
    }

    void OnDestroy()
    {
        if (upgradeManager != null) upgradeManager.UpgradesChanged -= ChooseBlockStrategy;
    }

    void Update()
    {
        bool guarding = CanBlockNow();
        if (guarding == IsGuarding) return;
        IsGuarding = guarding;
        GuardChanged?.Invoke(guarding);
    }

    void ChooseBlockStrategy()
    {
        if (omnidirectionalBlock || UpgradeManager.Has(AbilityType.Block360))
            blockStrategy = new OmnidirectionalBlock();
        else
            blockStrategy = new DirectionalBlock();
    }

    bool CanBlockNow()
    {
        if (!isBlocking) return false;
        if (playerHealth != null && (!playerHealth.IsAlive || playerHealth.IsReviving)) return false;

        if (requireStationaryBlock && playerMovement != null)
        {
            if (playerMovement.IsDashing) return false;
            if (!playerMovement.IsGrounded) return false;
            if (playerMovement.IsMovingHorizontally) return false;
        }
        return true;
    }

    public bool BlocksAttackFrom(Vector2? sourcePosition)
    {
        if (!CanBlockNow()) return false;
        if (playerMovement == null) return true;

        return blockStrategy.Blocks(transform.position, playerMovement.FacingDirection, sourcePosition);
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
        if(!canAttack){return;}
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        if (canAttack == true)
        {
            if (isBlocking) wasBlocking = 1;
            isBlocking = false;
            canAttack = false;
            myAnimator.SetTrigger("Attack");
            yield return new WaitForSeconds(0.5f);
            canAttack = true;
            if (wasBlocking == 1) isBlocking = true;
            wasBlocking = 0;
        }

    }

    public void EnableHitbox() => hitbox2D.EnableHitbox();
    public void DisableHitbox() => hitbox2D.DisableHitbox();
}