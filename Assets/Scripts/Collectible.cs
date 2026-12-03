using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10; // Puntos que otorga el coleccionable
    public AudioClip collectSound; // Sonido de recolección

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("[Collectible] '" + gameObject.name + "' recogido por '" + other.name + "' (+" + points + " puntos)");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(points); // Llama al método para sumar puntos
            }
            else
            {
                Debug.LogWarning("[Collectible] No se encontró GameManager.Instance en la escena.");
            }

            if (collectSound != null)
            {
                GameManager.PlaySound2D(collectSound); // Reproduce el sonido de recolección en 2D
            }

            Destroy(gameObject); // Destruye el coleccionable al ser recogido
        }
    }
}
