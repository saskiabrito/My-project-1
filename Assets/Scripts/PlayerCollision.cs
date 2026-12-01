using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip crashSound; // Sonido de colisión

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            AudioSource.PlayClipAtPoint(crashSound, transform.position); // Reproduce el sonido de colisión
            GameManager.Instance.GameOver();
        }
    }
}
