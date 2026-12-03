using UnityEngine;

public class ModificadorVida : MonoBehaviour
{
    public int cantidad = -10;   // negativo = daño, positivo = curación
    public bool destruirAlTocar = true;
    public AudioClip sonido;

    void OnTriggerEnter2D(Collider2D other)
    {
        Salud salud = other.GetComponentInParent<Salud>();

        if (salud != null)
        {
            string tipo = cantidad >= 0 ? "Curación" : "Daño";
            Debug.Log("[ModificadorVida] " + tipo + " ('" + gameObject.name + "') activado por '" + other.name + "' | Cantidad: " + cantidad);

            if (sonido != null)
            {
                GameManager.PlaySound2D(sonido);
            }

            salud.CambiarVida(cantidad);

            if (destruirAlTocar)
            {
                Debug.Log("[ModificadorVida] Destruyendo objeto '" + gameObject.name + "'");
                Destroy(gameObject);
            }
        }
    }
}
