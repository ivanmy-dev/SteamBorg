using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Fuerza de Dodge por Estado")]
    [SerializeField] private float dodgeIdleForceX = 4f;
    [SerializeField] private float dodgeWalkForceX = 6f;
    [SerializeField] private float dodgeRunForceX = 9f;
    [SerializeField] private float dodgeDuration = 0.4f;

    private Rigidbody2D rb;
    private Animator animator;
    private Sb_InputSystem steamBorgActions;
    private PlayerManager playerManager;
    private PlayerState preDodgeState;


    private float currentMoveSpeed;
    private Vector2 moveInput;
    private bool isFacingRight = true;
    private bool isGrounded;

    private bool shiftPressed;
    private bool isMoving;
    private bool isRunning;
    private bool isWalking;

    private bool isDodging = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        steamBorgActions = new Sb_InputSystem();
        playerManager = GetComponent<PlayerManager>();

    }

    private void OnEnable()
    {
        steamBorgActions.Enable();
        steamBorgActions.Gameplay.Movement.performed += OnMovePerformed;
        steamBorgActions.Gameplay.Movement.canceled += OnMoveCanceled;
        steamBorgActions.Gameplay.Run.performed += OnRunStarted;
        steamBorgActions.Gameplay.Run.canceled += OnRunCanceled;
        steamBorgActions.Gameplay.Jump.performed += OnJumpPerformed;
        steamBorgActions.Gameplay.Roll.performed += OnDodgePerformed;
    }

    private void OnDisable()
    {
        steamBorgActions.Gameplay.Movement.performed -= OnMovePerformed;
        steamBorgActions.Gameplay.Movement.canceled -= OnMoveCanceled;
        steamBorgActions.Gameplay.Run.performed -= OnRunStarted;
        steamBorgActions.Gameplay.Run.canceled -= OnRunCanceled;
        steamBorgActions.Gameplay.Jump.performed -= OnJumpPerformed;
        steamBorgActions.Gameplay.Roll.performed -= OnDodgePerformed;
        steamBorgActions.Disable();
    }

    private void Update()
    {
        CheckGroundStatus();
        HandleDirection();
        UpdateStates();
        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        if (isDodging)
        {
            float direction = isFacingRight ? 1f : -1f;
            float forceX = GetDodgeForceByState();

            rb.linearVelocity = new Vector2(forceX * direction, rb.linearVelocity.y);
            return;
        }

        HandleMovement();
    }


    private void HandleMovement()
    {
        if (!playerManager.CanMove)
            return;

        currentMoveSpeed = isRunning ? runSpeed : walkSpeed;

        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveInput.x * currentMoveSpeed;
        rb.linearVelocity = velocity;
    }

    private void UpdateStates()
    {
        isMoving = Mathf.Abs(moveInput.x) > 0.01f;
        isRunning = shiftPressed && isMoving;
        isWalking = isMoving && !isRunning;

        if (!isGrounded)
        {
            if (rb.linearVelocity.y > 0.1f)
            {
                playerManager.SetState(PlayerState.Jumping);
            }
            else if (rb.linearVelocity.y < -0.1f)
            {
                playerManager.SetState(PlayerState.Falling);
            }
        }
        else if (isRunning)
        {
            playerManager.SetState(PlayerState.Running);
        }
        else if (isWalking)
        {
            playerManager.SetState(PlayerState.Walking);
        }
        else
        {
            playerManager.SetState(PlayerState.Idle);
        }
    }
    private float GetDodgeForceByState()
    {
        switch (preDodgeState)
        {
            case PlayerState.Running:
                return dodgeRunForceX;
            case PlayerState.Walking:
                return dodgeWalkForceX;
            default:
                return dodgeIdleForceX;
        }
    }


    private void UpdateAnimations()
    {
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsWalking", isWalking);
        animator.SetBool("IsRunning", isRunning);
        animator.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    private void HandleDirection()
    {
        if (moveInput.x > 0 && !isFacingRight)
            Flip();
        else if (moveInput.x < 0 && isFacingRight)
            Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        if (isFacingRight)
        {
            transform.eulerAngles = Vector3.zero;
        }
        else
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void CheckGroundStatus()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
    }

    private void OnRunStarted(InputAction.CallbackContext ctx)
    {
        shiftPressed = true;
    }

    private void OnRunCanceled(InputAction.CallbackContext ctx)
    {
        shiftPressed = false;
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        if (isGrounded)
            Jump();
    }

    private void OnDodgePerformed(InputAction.CallbackContext ctx)
    {
        if (!playerManager.CanRoll || isDodging)
            return;
        StartCoroutine(Dodge());
    }

    private IEnumerator Dodge()
    {
        isDodging = true;
        preDodgeState = playerManager.CurrentState; // Guardamos el estado actual

        animator.SetTrigger("Roll");
        playerManager.SetState(PlayerState.Rolling);

        yield return new WaitForSeconds(dodgeDuration);

        isDodging = false;
        playerManager.SetState(PlayerState.Idle);
    }


    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
