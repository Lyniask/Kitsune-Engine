using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Hareket")]
    public float moveSpeed = 8f;
    public float jumpForce = 16f;

    [Header("Quicken (Dodge)")]
    public float dashSpeed = 24f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 0.6f;

    [Header("Zemin Kontrol")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;
    private int facingDir = 1;

    private bool isDashing;
    private float dashTimer;
    private float dashCdTimer;
    private float originalGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // Yön takibi
        if (moveInput > 0) { facingDir = 1; transform.localScale = new Vector3(1, 1.5f, 1); }
        else if (moveInput < 0) { facingDir = -1; transform.localScale = new Vector3(-1, 1.5f, 1); }

        // Zıplama
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isDashing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Dash (Quicken)
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCdTimer <= 0f && !isDashing)
        {
            StartDash();
        }

        if (dashCdTimer > 0f) dashCdTimer -= Time.deltaTime;

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f) EndDash();
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (!isDashing)
        {
            float speedMul = (KitsuneEngine.I != null) ? KitsuneEngine.I.MoveSpeedMultiplier : 1f;
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(facingDir * dashSpeed, 0f);
        }
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        dashCdTimer = dashCooldown;
        rb.gravityScale = 0f;
    }

    void EndDash()
    {
        isDashing = false;
        rb.gravityScale = originalGravity;
    }
}
