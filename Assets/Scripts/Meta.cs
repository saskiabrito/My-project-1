using System.Collections;
using UnityEngine;

public class Meta : MonoBehaviour
{
    [Header("Pipe Goal Settings")]
    public AudioClip pipeEnterSound;
    public Transform pipeEntryPoint;
    public float enterDuration = 0.65f;
    public float descendDistance = 1.1f;

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;

        StartCoroutine(EnterPipeRoutine(other.gameObject));
    }

    private IEnumerator EnterPipeRoutine(GameObject player)
    {
        if (pipeEnterSound != null)
        {
            AudioSource.PlayClipAtPoint(pipeEnterSound, GameManager.GetListenerPosition(), 1f);
        }

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null)
        {
            movement.SetCanMove(false);
        }

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = false;
        }

        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        int originalSortingOrder = sr != null ? sr.sortingOrder : 3;
        if (sr != null)
        {
            sr.sortingOrder = 1; // Detrás de la tubería
        }

        Vector3 startPos = player.transform.position;
        float targetX = pipeEntryPoint != null ? pipeEntryPoint.position.x : transform.position.x;
        Vector3 alignedPos = new Vector3(targetX, startPos.y, startPos.z);
        Vector3 endPos = alignedPos + Vector3.down * descendDistance;

        float elapsed = 0f;
        while (elapsed < enterDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / enterDuration);
            if (t < 0.25f)
            {
                player.transform.position = Vector3.Lerp(startPos, alignedPos, t / 0.25f);
            }
            else
            {
                player.transform.position = Vector3.Lerp(alignedPos, endPos, (t - 0.25f) / 0.75f);
            }
            yield return null;
        }

        if (sr != null)
        {
            sr.sortingOrder = originalSortingOrder;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Victory();
        }
    }
}
