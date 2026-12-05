using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol")]
    public Transform pointA;
    public Transform pointB;
    public float patrolLeftOffset = 2f;
    public float patrolRightOffset = 2f;
    public float speed = 2f;

    [Header("Combat")]
    public int damage = 1;
    public AudioClip hitSound;

    [Header("Animation")]
    public Sprite[] walkSprites;
    public float animationFps = 6f;

    private Vector3 leftTarget;
    private Vector3 rightTarget;
    private bool movingRight = true;
    private SpriteRenderer spriteRenderer;
    private float animTimer = 0f;
    private int animFrame = 0;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (pointA != null && pointB != null)
        {
            leftTarget = pointA.position.x <= pointB.position.x ? pointA.position : pointB.position;
            rightTarget = pointA.position.x <= pointB.position.x ? pointB.position : pointA.position;
        }
        else
        {
            Vector3 origin = transform.position;
            leftTarget = new Vector3(origin.x - Mathf.Abs(patrolLeftOffset), origin.y, origin.z);
            rightTarget = new Vector3(origin.x + Mathf.Abs(patrolRightOffset), origin.y, origin.z);
        }

        UpdateFacing();
    }

    void Update()
    {
        Vector3 target = movingRight ? rightTarget : leftTarget;
        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, new Vector3(target.x, transform.position.y, transform.position.z), step);

        if (Mathf.Abs(transform.position.x - target.x) <= 0.03f)
        {
            movingRight = !movingRight;
            UpdateFacing();
        }

        if (spriteRenderer != null && walkSprites != null && walkSprites.Length > 1 && animationFps > 0f)
        {
            animTimer += Time.deltaTime;
            float frameDuration = 1f / animationFps;
            if (animTimer >= frameDuration)
            {
                animTimer -= frameDuration;
                animFrame = (animFrame + 1) % walkSprites.Length;
                spriteRenderer.sprite = walkSprites[animFrame];
            }
        }
    }

    private void UpdateFacing()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !movingRight;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void TryDamagePlayer(GameObject targetObj)
    {
        if (!targetObj.CompareTag("Player")) return;

        Salud salud = targetObj.GetComponentInParent<Salud>();
        if (salud != null && salud.PuedeRecibirDano())
        {
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, GameManager.GetListenerPosition(), 1f);
            }
            salud.CambiarVida(-damage);
        }
    }
}
