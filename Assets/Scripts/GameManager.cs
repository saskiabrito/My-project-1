using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public AudioClip gameOverSound;

    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        if (scoreText == null)
        {
            GameObject scoreObj = GameObject.Find("Score");
            if (scoreObj != null)
            {
                scoreText = scoreObj.GetComponent<TMP_Text>();
            }
        }

        Debug.Log("[GameManager] Inicializado correctamente.");
    }

    void Start()
    {
        UpdateScoreUI();
        Debug.Log("[GameManager] Juego iniciado. Puntaje inicial: " + score);
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
        Debug.Log("[GameManager] +" + points + " puntos | Puntaje total: " + score);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        else
        {
            Debug.LogWarning("[GameManager] scoreText no está asignado en el Inspector.");
        }
    }

    public static void PlaySound2D(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("[Audio] Se intentó reproducir un AudioClip nulo (no asignado).");
            return;
        }

        GameObject audioObj = new GameObject("TempAudio2D_" + clip.name);
        AudioSource source = audioObj.AddComponent<AudioSource>();
        source.clip = clip;
        source.spatialBlend = 0f; // Audio 2D puro para que se escuche fuerte sin atenuación por distancia Z
        source.volume = 1f;
        source.playOnAwake = false;
        source.ignoreListenerPause = true;
        source.Play();

        Debug.Log("[Audio] Reproduciendo sonido: " + clip.name);

        if (Time.timeScale > 0f)
        {
            Destroy(audioObj, clip.length + 0.1f);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("[GameManager] ¡GAME OVER!");

        if (gameOverSound != null)
        {
            PlaySound2D(gameOverSound);
        }

        Time.timeScale = 0f; // Pausa el juego
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Muestra el panel de Game Over
        }
    }

    public void RestartGame()
    {
        Debug.Log("[GameManager] Reiniciando escena: " + SceneManager.GetActiveScene().name);
        Time.timeScale = 1f; // Reanuda el juego
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Recarga la escena actual
    }
}
