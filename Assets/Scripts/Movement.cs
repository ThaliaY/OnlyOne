using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    private Vector2 moveInput;
    private Rigidbody2D rb;
    private Animator animator;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private bool isGrounded;
    private bool isJumpPressed;

    [Header("Jump Parameters")]
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;
    public float coyoteTime = 0.2f;
    public float jumpBufferTime = 0.2f;
    
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private bool isJumping;
    private BoxCollider2D colliderx;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        animator = GetComponent<Animator>();
        colliderx = GetComponent<BoxCollider2D>();
    }
    
    public void SetStandingCollider()
    {
        colliderx.offset.Set(colliderx.offset.x, 0.0422775f);
        colliderx.size.Set(colliderx.size.x, 0.6571311f);
    }
    
    public void SetCrouchingCollider()
    {
        colliderx.offset.Set(colliderx.offset.x, -2.980232e-08f);
        colliderx.size.Set(colliderx.size.x, 0.7416862f);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log($"Move input: {moveInput}");
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpBufferCounter = jumpBufferTime;
            isJumpPressed = true;
        }

        if (context.canceled)
        {
            isJumpPressed = false;
            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
                isJumping = false;
            }
        }
    }

    private void FixedUpdate()
    {
        // Smooth acceleration to target speed to prevent sticking against walls
        float targetSpeed = moveInput.x * moveSpeed;
        float speedDiff = targetSpeed - rb.linearVelocity.x;
        float accelRate = 10f; // Adjust this value to control acceleration speed
        rb.AddForce(Vector2.right * speedDiff * accelRate, ForceMode2D.Force);
        Debug.Log($"targetSpeed: {targetSpeed}, current velocity.x: {rb.linearVelocity.x}, speedDiff: {speedDiff}");
        
        // Check if grounded using overlap check
        Vector3 checkPos = groundCheck != null ? groundCheck.position : transform.position + Vector3.down * 0.5f;
        Collider2D hitCollider = Physics2D.OverlapCircle(checkPos, groundCheckRadius, groundLayer);
        isGrounded = hitCollider != null;
        
        // Handle jump mechanics
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            isJumping = false;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0 && coyoteTimeCounter > 0 && !isJumping)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0;
            coyoteTimeCounter = 0;
            isJumping = true;
        }

        jumpBufferCounter -= Time.deltaTime;

        // Apply better jump physics
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !isJumpPressed)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
        
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(moveInput.x));
        
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveInput.x), 1, 1);
        }
    }
}
