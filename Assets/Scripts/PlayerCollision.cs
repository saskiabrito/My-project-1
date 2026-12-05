using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip crashSound;
    public int obstacleDamage = 1;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Salud salud = GetComponent<Salud>();
            if (salud != null)
            {
                if (!salud.PuedeRecibirDano()) return;

                if (crashSound != null)
                {
                    AudioSource.PlayClipAtPoint(crashSound, GameManager.GetListenerPosition(), 1f);
                }

                salud.CambiarVida(-obstacleDamage);
            }
            else
            {
                if (crashSound != null)
                {
                    AudioSource.PlayClipAtPoint(crashSound, GameManager.GetListenerPosition(), 1f);
                }

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }
        }
    }
}
