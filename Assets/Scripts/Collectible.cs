using UnityEngine;

public class Collective : MonoBehaviour
{
        public int points = 10; // Puntos que otorga el coleccionable
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                GameManager.Instance.AddScore(points); // Llama al método para sumar puntos 
                AudioSource.PlayClipAtPoint(collectSound, transform.position); // Reproduce el sonido de recolección                
                Destroy(gameObject); // Destruye el coleccionable al ser recogido
            }
        }
}
