using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 7f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Sprite Animation")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite jumpSprite;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField] private float walkFps = 10f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private bool isLocked;
    private float jumpCooldownTimer;

    private float animTimer;
    private int walkIndex;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isLocked) return;

        if (jumpCooldownTimer > 0f)
            jumpCooldownTimer -= Time.deltaTime;

        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput != 0f)
            transform.localScale = new Vector3(
                Mathf.Sign(moveInput) * Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );

        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded && jumpCooldownTimer <= 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpCooldownTimer = 0.15f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayJumpSfx();
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetWalking(isGrounded && Mathf.Abs(moveInput) > 0.01f);

        UpdateSprite();
    }

    private void FixedUpdate()
    {
        if (isLocked) return;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    public void LockMovement()
    {
        isLocked = true;
        moveInput = 0f;
        rb.linearVelocity = Vector2.zero;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetWalking(false);

        animTimer = 0f;
        walkIndex = 0;
        if (spriteRenderer != null && idleSprite != null)
            spriteRenderer.sprite = idleSprite;
    }

    private void UpdateSprite()
    {
        if (spriteRenderer == null) return;

        if (!isGrounded && jumpSprite != null)
        {
            spriteRenderer.sprite = jumpSprite;
            animTimer = 0f;
            walkIndex = 0;
            return;
        }

        if (Mathf.Abs(moveInput) > 0.01f && walkFrames != null && walkFrames.Length > 0)
        {
            animTimer += Time.deltaTime * walkFps;
            if (animTimer >= 1f)
            {
                animTimer = 0f;
                walkIndex = (walkIndex + 1) % walkFrames.Length;
            }
            spriteRenderer.sprite = walkFrames[walkIndex];
        }
        else if (idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
            animTimer = 0f;
            walkIndex = 0;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}