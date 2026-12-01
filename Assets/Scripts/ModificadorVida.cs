using UnityEngine;

public class ModificadorVida : MonoBehaviour
{
    public int cantidad = -10;   // negativo = daño, positivo = curación
    public bool destruirAlTocar = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        Salud salud = other.GetComponent<Salud>();

        if (salud != null)
        {
            salud.CambiarVida(cantidad);

            if (destruirAlTocar)
                Destroy(gameObject);
        }
    }
}