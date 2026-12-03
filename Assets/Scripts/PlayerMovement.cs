using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    public AudioSource audioSource; // Referencia al AudioSource para el sonido de salto
    public AudioClip jumpsound;

    private Rigidbody2D rb;
    private float moveInput;
    private Animator animator;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        Debug.Log("[PlayerMovement] Jugador listo | Velocidad: " + speed + " | Fuerza de salto: " + jumpForce);
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        }

        if (Input.GetButtonDown("Jump") && isGrounded && rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            Debug.Log("[PlayerMovement] Salto ejecutado");

            if (jumpsound != null)
            {
                if (audioSource != null)
                {
                    audioSource.spatialBlend = 0f;
                    audioSource.PlayOneShot(jumpsound);
                    Debug.Log("[Audio] Reproduciendo sonido de salto: " + jumpsound.name);
                }
                else
                {
                    GameManager.PlaySound2D(jumpsound);
                }
            }
            else
            {
                Debug.LogWarning("[PlayerMovement] jumpsound no está asignado.");
            }
        }

        if (animator != null)
        {
            animator.SetBool("isJumping", !isGrounded);
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
    }
}
