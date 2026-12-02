using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Cinemachine;

// player movement
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float RunSpeed = 5f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float climbSpeed = 2f;
    [SerializeField] float dashDuration = 0.2f;
    [SerializeField] float dashCooldown = 0.5f;
    [SerializeField] float standardGravityScale = 2.5f;
    [SerializeField] Vector2 deathLaunch = new Vector2 (10f,20f);
    [SerializeField] float dashDistance = 3f;
    [SerializeField] float groundedGrace = 0.1f;
    float lastGroundedTime = -100f;

    // stop animation flicker between grounded and falling
    bool GroundedForAnimation => Time.time - lastGroundedTime < groundedGrace;
    Vector2 moveInput;
    public Rigidbody2D myRigidbody;
    BoxCollider2D FeetCollider;
    Animator myAnimator;
    CapsuleCollider2D BodyCollider;
    PlayerHealth playerHealth;
    ContactFilter2D groundFilter;
    bool canShoot = true;
    int facingDirection = 1;
    public int FacingDirection => facingDirection;
    int jumpcount = 0;
    public Vector3 lastCheckpointPosition;
    public bool hasCheckpoint = false;
    bool canDash = true;
    public bool isInvunerable = false;

    // used for player VFX and SFX
    public event System.Action Jumped;
    public event System.Action DashStarted;
    public event System.Action Footstep;
    public event System.Action Landed;
    public event System.Action AirJumped;
    // small falls don't cause particles or animation
    [SerializeField] float minAirTimeForLanding = 20f;
    float airTime = 0f;

    public PlayerMovementState MoveState { get; private set; }
    public PlayerMovementState ClimbState { get; private set; }
    public PlayerMovementState DashState { get; private set; }
    PlayerMovementState state;

    bool IsControllable => playerHealth.IsAlive && !playerHealth.IsReviving;

    public bool IsDashing => state is PlayerDashState;
    public bool IsClimbing => state is PlayerClimbState;
    public bool IsGrounded => FeetCollider.IsTouching(groundFilter);
    public bool IsMovingHorizontally => Mathf.Abs(moveInput.x) > Mathf.Epsilon;
    public bool TouchingClimbable => FeetCollider.IsTouchingLayers(LayerMask.GetMask("Climbing"));


    public Vector2 GetPosition()
    { return transform.position; }
    public void SetPosition(Vector2 pos)
    { transform.position = pos; }

    void Awake()
    {
        MoveState = new PlayerMoveState(this);
        ClimbState = new PlayerClimbState(this);
        DashState = new PlayerDashState(this);
        state = MoveState;
        groundFilter = new ContactFilter2D();
        // enemies count as ground (prevent flying glitch)
        groundFilter.SetLayerMask(LayerMask.GetMask("Ground", "Enemy"));
        // prevent wall climb glitch
        groundFilter.SetNormalAngle(45f, 135f);
    }

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        FeetCollider = GetComponent<BoxCollider2D>();
        BodyCollider = GetComponent<CapsuleCollider2D>();
        playerHealth = GetComponent<PlayerHealth>();
        myRigidbody.gravityScale = standardGravityScale;
        lastCheckpointPosition = transform.position;
        hasCheckpoint = true;
        playerHealth.Downed += StopMovement;
        // camera set to player when load
        CinemachineBrain brain = Camera.main.GetComponent<CinemachineBrain>();
        if (brain != null)
        {
            var vcam = FindFirstObjectByType<CinemachineCamera>();
            if (vcam != null)
            {
                vcam.OnTargetObjectWarped(transform, transform.position - vcam.transform.position);
            }
        }
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.Downed -= StopMovement;
    }

    void Update()
    {
        CheckLanding();
        if (IsGrounded) lastGroundedTime = Time.time;
        // controls off if dead or reviving
        if(!IsControllable){return;}
        if (IsGrounded) airJumpsUsed = 0;
        // switches running or dashing
        state.Tick();
        FlipSprite();
        UpdateAnimatorState();
    }

    public void ChangeState(PlayerMovementState newState)
    {
        state = newState;
        state.Enter();
    }

    // called my Input SYS
    void OnMove(InputValue value)
    {
        if(!IsControllable){return;}
        moveInput = value.Get<Vector2>();
    }
    // called my Input SYS
    public void StopMovement()
    {
        moveInput = Vector2.zero;
    }
    int airJumpsUsed = 0;
    // Hermes legendary double jump
    int MaxAirJumps => UpgradeManager.Has(AbilityType.DoubleJump) ? 1 : 0;
    // called my Input SYS
    void OnJump(InputValue value)
    {
        if (!IsControllable) return;
        if (!value.isPressed) return;

        if (IsGrounded || IsClimbing)
        {
            airJumpsUsed = 0;
            Jump();
        }
        else if (airJumpsUsed < MaxAirJumps)
        {
            airJumpsUsed++;
            Jump();
            AirJumped?.Invoke();
        }
    }

    void Jump()
    {
        // end ground grace (stop animation flicker)
        lastGroundedTime = -100f;
        myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, jumpSpeed);
        myAnimator.SetTrigger("Jump");
        Jumped?.Invoke();
    }

    void UpdateAnimatorState()
    {
        myAnimator.SetBool("IsGrounded", GroundedForAnimation);
        myAnimator.SetFloat("VerticalVelocity", myRigidbody.linearVelocity.y);
    }


    public void Run()
    {
        float speed = RunSpeed;
        if (UpgradeManager.Instance != null) speed *= UpgradeManager.Instance.MoveSpeedMultiplier;
        Vector2 playerVelocity = new Vector2(moveInput.x * speed, myRigidbody.linearVelocity.y);
        myRigidbody.linearVelocity = playerVelocity;

        bool hasHorizontalSpeed = Mathf.Abs(myRigidbody.linearVelocity.x) > Mathf.Epsilon;
        myAnimator.SetBool("isRunning", hasHorizontalSpeed);

        if(moveInput.x > 0)
        {
            facingDirection = 1;
        }
        else if(moveInput.x < 0)
        {
            facingDirection = -1;
        }
    }

    // called by animation
    public void OnFootstepFrame()
    {
        if (IsGrounded) Footstep?.Invoke();
    }

    public void Climb()
    {
        Vector2 climbVelocity = new Vector2 (myRigidbody.linearVelocity.x, moveInput.y * climbSpeed);
        myRigidbody.linearVelocity = climbVelocity;
        myRigidbody.gravityScale = 0;
    }
    void CheckLanding()
    {
        if (IsClimbing) { airTime = 0f; return; }

        if (!IsGrounded)
        {
            airTime += Time.deltaTime;
            return;
        }

        if (airTime >= minAirTimeForLanding) Landed?.Invoke();
        airTime = 0f;
    }

    public void ResetGravity()
    {
        myRigidbody.gravityScale = standardGravityScale;
    }

    void FlipSprite()
    {
        transform.localScale = new Vector2(facingDirection, 1f);
    }

    // sprint button = dash
    void OnSprint(InputValue value)
    {
        if(!IsControllable) {return;}

        if(value.isPressed && canDash && !IsDashing)
        {
            ChangeState(DashState);
        }
    }

    public IEnumerator Dash()
    {
        DashStarted?.Invoke();
        canDash = false;
        myAnimator.SetBool("IsDashing", true);


        // dash in player facing direction
        float dashDirection = Mathf.Sign(transform.localScale.x);
        Vector2 startPos = transform.position;
        Vector2 targetPos = startPos + new Vector2(dashDirection * dashDistance, 0f);

        float originalGravity = myRigidbody.gravityScale;
        // no gravity during dash
        myRigidbody.gravityScale = 0f;

        float elapsed = 0f;
        while (elapsed < dashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dashDuration;
            // moves smoothly from start to end (no teleporting or flickering)
            Vector2 newPos = Vector2.Lerp(startPos, targetPos, t);
            myRigidbody.MovePosition(newPos);
            yield return null;
        }

        myRigidbody.gravityScale = originalGravity;
        myAnimator.SetBool("IsDashing", false);
        ChangeState(MoveState);

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
