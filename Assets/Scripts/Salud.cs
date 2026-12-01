using UnityEngine;

public class Salud : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    void Start()
    {
        vidaActual = vidaMaxima;
    }

    public void CambiarVida(int cantidad)
    {
        vidaActual = Mathf.Clamp(vidaActual + cantidad, 0, vidaMaxima);
        Debug.Log("Vida: " + vidaActual);

        if (vidaActual <= 0)
        {
            GameManager.Instance.GameOver();
        }
    }
}
