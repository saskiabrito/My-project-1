using System.Collections;
using UnityEngine;

public class Salud : MonoBehaviour
{
    public int vidaMaxima = 3;
    public int vidaActual;
    public float tiempoInvulnerabilidad = 1.0f;

    private float ultimoDanoTiempo = -10f;
    private SpriteRenderer spriteRenderer;
    private Coroutine flashCoroutine;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        vidaActual = vidaMaxima;
    }

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHeartsUI(vidaActual, vidaMaxima);
        }
    }

    public bool PuedeRecibirDano()
    {
        return vidaActual > 0 && Time.time >= ultimoDanoTiempo + tiempoInvulnerabilidad;
    }

    public void CambiarVida(int cantidad)
    {
        if (vidaActual <= 0) return;

        if (cantidad < 0)
        {
            if (!PuedeRecibirDano()) return;
            ultimoDanoTiempo = Time.time;

            if (spriteRenderer != null)
            {
                if (flashCoroutine != null) StopCoroutine(flashCoroutine);
                flashCoroutine = StartCoroutine(FlashInvulnerabilidad());
            }
        }

        vidaActual = Mathf.Clamp(vidaActual + cantidad, 0, vidaMaxima);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHeartsUI(vidaActual, vidaMaxima);

            if (vidaActual <= 0)
            {
                GameManager.Instance.GameOver();
            }
        }
    }

    private IEnumerator FlashInvulnerabilidad()
    {
        float endTime = Time.time + tiempoInvulnerabilidad;
        while (Time.time < endTime)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(1f, 0.45f, 0.45f, 0.55f);
            }
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.white;
            }
            yield return new WaitForSeconds(0.1f);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }
    }
}
