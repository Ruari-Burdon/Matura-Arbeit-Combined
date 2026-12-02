using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// player attacks and blocks
public class PlayerBlockAttack : MonoBehaviour
{
    Animator myAnimator;
    Hitbox2D hitbox2D;
    PlayerHealth playerHealth;
    PlayerMovement playerMovement;
    UpgradeManager upgradeManager;
    DialogueBox dialogueBox;
    // normal block only at front but Athena legendary 360
    IBlockStrategy blockStrategy = new DirectionalBlock();

    public bool isBlocking = false;
    public bool canAttack = true;

    // just for testing athena legendary
    [SerializeField] bool omnidirectionalBlock = false;

    // only block when standing still
    [SerializeField] bool requireStationaryBlock = true;

    // player base dmg
    [SerializeField] int attackDamage = 10;
    public int AttackDamage => attackDamage;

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
        dialogueBox = FindFirstObjectByType<DialogueBox>();
        // fixes block vanishing if holding during dialogue
        if (dialogueBox != null) dialogueBox.PlayerControlChanged += OnPlayerControlChanged;
    }

    void OnDestroy()
    {
        if (upgradeManager != null) upgradeManager.UpgradesChanged -= ChooseBlockStrategy;
        if (dialogueBox != null) dialogueBox.PlayerControlChanged -= OnPlayerControlChanged;
    }

    void OnPlayerControlChanged(bool hasControl)
    {
        if (hasControl) RefreshBlockFromInput();
    }

    void Update()
    {
        bool guarding = CanBlockNow();
        // Athena legendary check guardchanged
        if (guarding == IsGuarding) return;
        IsGuarding = guarding;
        GuardChanged?.Invoke(guarding);
    }

    void ChooseBlockStrategy()
    {
        // Athena Legendary 360 block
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

    // called by Input SYS
    void OnBlock(InputValue value)
    {
        if (!playerHealth.IsAlive || playerHealth.IsReviving) return;
        SetBlocking(value.isPressed);
    }
    // called by Input SYS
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
            // attack stops block
            isBlocking = false;
            canAttack = false;
            myAnimator.SetTrigger("Attack");
            // attack cooldown
            yield return new WaitForSeconds(0.5f);
            canAttack = true;
            RefreshBlockFromInput();
        }
    }

    void SetBlocking(bool value)
    {
        isBlocking = value;
        myAnimator.SetBool("IsBlocking", value);
        // prevent hitting enemies while blocking (old bug idk why but this fixed)
        hitbox2D.canHit = !value;
    }

    public void RefreshBlockFromInput()
    {
        PlayerInput input = GetComponent<PlayerInput>();
        bool held = input != null && input.actions["Block"].IsPressed();
        SetBlocking(held);
    }

    // called by animation events
    public void EnableHitbox() => hitbox2D.EnableHitbox();
    public void DisableHitbox() => hitbox2D.DisableHitbox();
}