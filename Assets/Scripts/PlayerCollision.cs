using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip crashSound; // Sonido de colisión

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("[PlayerCollision] Colisión con obstáculo: '" + collision.gameObject.name + "'");

            if (crashSound != null)
            {
                GameManager.PlaySound2D(crashSound); // Reproduce el sonido de colisión en 2D
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
            else
            {
                Debug.LogWarning("[PlayerCollision] No se encontró GameManager.Instance en la escena.");
            }
        }
    }
}
