using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10;
    public AudioClip collectSound;
    public float bobAmplitude = 0.08f;
    public float bobFrequency = 3.5f;

    private Vector3 startPos;
    private bool collected = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (bobAmplitude > 0f)
        {
            float offsetY = Mathf.Sin(Time.time * bobFrequency + startPos.x) * bobAmplitude;
            transform.position = new Vector3(startPos.x, startPos.y + offsetY, startPos.z);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(points);
        }

        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, GameManager.GetListenerPosition(), 1f);
        }

        Destroy(gameObject);
    }
}
