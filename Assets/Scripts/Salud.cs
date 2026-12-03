using UnityEngine;

public class Salud : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    void Start()
    {
        vidaActual = vidaMaxima;
        Debug.Log("[Salud] '" + gameObject.name + "' inició con vida: " + vidaActual + "/" + vidaMaxima);
    }

    public void CambiarVida(int cantidad)
    {
        vidaActual = Mathf.Clamp(vidaActual + cantidad, 0, vidaMaxima);
        Debug.Log("[Salud] Cambio: " + cantidad + " | Vida actual: " + vidaActual + "/" + vidaMaxima);

        if (vidaActual <= 0)
        {
            Debug.Log("[Salud] La vida llegó a 0 -> Ejecutando GameOver()");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
            else
            {
                Debug.LogWarning("[Salud] No se encontró GameManager.Instance en la escena.");
            }
        }
    }
}
