using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Sprinting")]
    public bool canSprint = true;
    public bool sprinting;
    public float speedMultiplier = 1.5f;

    public GroundCheck groundCheck;
    [SerializeField]float originalMoveSpeed;
    public float moveSpeed;
    public float jumpForce; // how high the player can jump
    public Rigidbody2D rb;
    public Vector2 moveInput; // input for horizontal movement
    public float maxFallSpeed = 20f; // maximum fall speed
    public float acceleration = 20f; // how fast the player accelerates to max speed
    public float deceleration = 20f; // how fast the player deccelerates to 0 speed

    [Header("Animation")]
    [SerializeField] Animator animator;
    static readonly int SpeedHash      = Animator.StringToHash("Speed");
    static readonly int JumpHash       = Animator.StringToHash("Jump");
    static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    void Update()
    {
        if (animator == null) return;

        // Always send everything; the Animator's arrows decide which animation wins
        animator.SetFloat(SpeedHash, Mathf.Abs(rb.linearVelocity.x));
        animator.SetFloat(JumpHash, rb.linearVelocity.y); // positive = rising, negative = falling
        animator.SetBool(IsGroundedHash, groundCheck.isGrounded);
    }
    
    void Start()
    {
        originalMoveSpeed = moveSpeed;
    }

    #region Player Input methods to call from the Input System
    // the following methods in this region
    // call the corresponding methods in the Movement class

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        if (moveInput == Vector2.zero) return;

        // if pressing up or down dont do anything
        if (moveInput.x != 0f)
            transform.localScale = new Vector3(Mathf.Sign(moveInput.x), 1f, 1f);

        //transform.localScale = new Vector3(moveInput.x, 1f, 1f);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!groundCheck.isGrounded) return;
            Jump();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Sprint();
        }
        else if (context.canceled)
        {
            Sprint();
        }
    }
    #endregion



    void FixedUpdate()
    {
        // Set the player's linearVelocity for horizontal movement
        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
        }
    
        //Vector2 move = moveInput.normalized;
        Vector2 move = new Vector2(moveInput.x, 0f);

        Vector2 moveDirection = transform.forward * move.y + transform.right * move.x;

        Vector2 currentVel = rb.linearVelocity;
        Vector2 targetVelocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed);

        float rate = (moveInput.sqrMagnitude > 0.01f) ? acceleration: deceleration;
        Vector2 horizontalVel = new Vector2(currentVel.x, 0f);
        Vector2 newHorizontal = Vector2.MoveTowards(horizontalVel, targetVelocity, rate * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector2(newHorizontal.x, currentVel.y);

        //rb.linearVelocity = new Vector2(move.x * moveSpeed, rb.linearVelocity.y);
    }

    // handles the actual jumping logic
    void Jump()
    {
        // rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // Reset vertical velocity before applying jump force
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    // handles the sprinting logic
    void Sprint()
    {
        if (!canSprint && sprinting)
        {
            moveSpeed = originalMoveSpeed;
            sprinting = false;
            return;
        }
        else if (!canSprint && !sprinting)
        {
            return;
        }

        if (sprinting)
        {
            moveSpeed = originalMoveSpeed;
            sprinting = false;
            return;
        }

        sprinting = true;
        moveSpeed *= speedMultiplier;
    }

}
