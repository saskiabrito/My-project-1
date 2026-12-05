using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5.5f;
    public float jumpForce = 9.5f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.16f;
    public LayerMask groundLayer;
    public float fallLimitY = -12f;

    [Header("Ladder & Water")]
    public float climbSpeed = 4.5f;
    [Range(0.1f, 1f)]
    public float waterSpeedMultiplier = 0.5f;
    [Range(0.1f, 1f)]
    public float waterJumpMultiplier = 0.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    [FormerlySerializedAs("jumpsound")]
    public AudioClip jumpSound;

    private Rigidbody2D rb;
    private float moveInput;
    private float verticalInput;
    private Animator animator;
    private bool isGrounded;
    private bool canMove = true;
    private Vector3 initialScale;

    private float defaultGravityScale = 1f;
    private int ladderOverlapCount = 0;
    private int waterOverlapCount = 0;
    private bool isClimbing = false;

    public bool IsClimbing => isClimbing;
    public bool IsInWater => waterOverlapCount > 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        initialScale = transform.localScale;
        if (Mathf.Approximately(initialScale.x, 0f)) initialScale = Vector3.one;

        if (rb != null)
        {
            defaultGravityScale = rb.gravityScale;
        }

        if (audioSource == null || audioSource.gameObject != gameObject)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    void Update()
    {
        if (!canMove || Time.timeScale == 0f)
        {
            moveInput = 0f;
            verticalInput = 0f;
            return;
        }

        moveInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (moveInput > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        else if (moveInput < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        if (ladderOverlapCount > 0 && Mathf.Abs(verticalInput) > 0.05f)
        {
            isClimbing = true;
        }
        else if (ladderOverlapCount <= 0)
        {
            isClimbing = false;
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            isClimbing = false;
            if (rb != null)
            {
                rb.gravityScale = defaultGravityScale;
                float effectiveJump = IsInWater ? jumpForce * waterJumpMultiplier : jumpForce;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, effectiveJump);
            }

            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }
        else if (Input.GetButtonDown("Jump") && isClimbing)
        {
            isClimbing = false;
            if (rb != null)
            {
                rb.gravityScale = defaultGravityScale;
                float effectiveJump = IsInWater ? jumpForce * waterJumpMultiplier : jumpForce;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, effectiveJump);
            }
        }

        if (animator != null)
        {
            animator.SetBool("isJumping", !isGrounded && !isClimbing);
        }

        if (transform.position.y < fallLimitY && GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }

    void FixedUpdate()
    {
        if (rb == null || !canMove) return;

        float effectiveSpeed = IsInWater ? speed * waterSpeedMultiplier : speed;

        if (isClimbing && ladderOverlapCount > 0)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(moveInput * effectiveSpeed, verticalInput * climbSpeed);
        }
        else
        {
            rb.gravityScale = defaultGravityScale;
            rb.linearVelocity = new Vector2(moveInput * effectiveSpeed, rb.linearVelocity.y);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            ladderOverlapCount++;
        }
        else if (other.CompareTag("Water"))
        {
            waterOverlapCount++;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            if (ladderOverlapCount <= 0) ladderOverlapCount = 1;
            if (Mathf.Abs(verticalInput) > 0.05f)
            {
                isClimbing = true;
            }
        }
        else if (other.CompareTag("Water"))
        {
            if (waterOverlapCount <= 0) waterOverlapCount = 1;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            ladderOverlapCount = Mathf.Max(0, ladderOverlapCount - 1);
            if (ladderOverlapCount == 0)
            {
                isClimbing = false;
                if (rb != null) rb.gravityScale = defaultGravityScale;
            }
        }
        else if (other.CompareTag("Water"))
        {
            waterOverlapCount = Mathf.Max(0, waterOverlapCount - 1);
        }
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!canMove && rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
