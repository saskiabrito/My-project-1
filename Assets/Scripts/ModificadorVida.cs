using UnityEngine;

public class ModificadorVida : MonoBehaviour
{
    public int cantidad = -1;
    public bool destruirAlTocar = true;
    public AudioClip sonido;

    private bool usado = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (destruirAlTocar && usado) return;

        Salud salud = other.GetComponentInParent<Salud>();
        if (salud == null) return;

        if (cantidad < 0 && !salud.PuedeRecibirDano()) return;

        if (destruirAlTocar) usado = true;

        if (sonido != null)
        {
            AudioSource.PlayClipAtPoint(sonido, GameManager.GetListenerPosition(), 1f);
        }

        salud.CambiarVida(cantidad);

        if (destruirAlTocar)
        {
            Destroy(gameObject);
        }
    }
}
