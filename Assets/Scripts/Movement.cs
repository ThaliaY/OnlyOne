using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Jump")]
    public float jumpForce = 10f;
    public float coyoteTime = 0.2f;
    public float jumpBufferTime = 0.2f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        animator = GetComponent<Animator>();
        Globals.OnReset += HandleReset;
    }

    private void OnDestroy()
    {
        Globals.OnReset -= HandleReset;
    }
    private void HandleReset()
    {
        // The replay system will handle repositioning and input
        // Just report completion for this script's reset task
        Globals.ResetTaskCompleted();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpBufferCounter = jumpBufferTime;
        }

        if (context.canceled && rb.linearVelocity.y > 0f)
        {
            // optional: short hop when releasing jump early
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }

    private void FixedUpdate()
    {
        // Ground check (raycast straight down)
        Vector3 checkPos = groundCheck != null ? groundCheck.position : transform.position + Vector3.down * 0.5f;
        RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, groundCheckDistance, groundLayer);
        isGrounded = hit.collider != null;

        // Coyote time
        if (isGrounded)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.fixedDeltaTime;

        // Jump buffer
        jumpBufferCounter -= Time.fixedDeltaTime;

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }

        // Horizontal movement
        float targetX = moveInput.x * moveSpeed;
        rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);

        // Animator
        if (animator != null)
        {
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetFloat("Speed", Mathf.Abs(moveInput.x));
            animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        }

        // Face direction
        if (Mathf.Abs(moveInput.x) > 0.01f)
            transform.localScale = new Vector3(Mathf.Sign(moveInput.x), 1f, 1f);
    }
}
