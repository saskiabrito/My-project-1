using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Score")]
    public int score = 0;
    public TMP_Text scoreText;

    [Header("Health UI")]
    public Image[] heartImages;
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;

    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public TMP_Text gameOverScoreText;
    public TMP_Text victoryScoreText;

    [Header("Audio")]
    public AudioClip gameOverSound;
    public AudioClip victorySound;

    private bool isGameOver = false;
    private bool isVictory = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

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
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        UpdateScoreUI();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Salud salud = playerObj.GetComponent<Salud>();
            if (salud != null)
            {
                UpdateHeartsUI(salud.vidaActual, salud.vidaMaxima);
            }
        }
    }

    public void AddScore(int points)
    {
        if (isGameOver || isVictory) return;

        score += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString("000");
        }
    }

    public void UpdateHeartsUI(int currentHealth, int maxHealth)
    {
        if (heartImages == null || heartImages.Length == 0) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;

            bool active = i < maxHealth;
            heartImages[i].gameObject.SetActive(active);
            if (!active) continue;

            bool isFull = i < currentHealth;
            if (fullHeartSprite != null && emptyHeartSprite != null)
            {
                heartImages[i].sprite = isFull ? fullHeartSprite : emptyHeartSprite;
                heartImages[i].color = Color.white;
            }
            else
            {
                heartImages[i].color = isFull ? Color.red : new Color(0.3f, 0.3f, 0.3f, 0.6f);
            }
        }
    }

    public static Vector3 GetListenerPosition()
    {
        if (Camera.main != null) return Camera.main.transform.position;
        return Vector3.zero;
    }

    public static void PlaySound2D(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, GetListenerPosition(), 1f);
    }

    private void StopBackgroundMusic()
    {
        GameObject musicObj = GameObject.Find("MusicManager");
        if (musicObj != null)
        {
            AudioSource[] sources = musicObj.GetComponents<AudioSource>();
            foreach (AudioSource src in sources)
            {
                if (src != null && src.isPlaying)
                {
                    src.Stop();
                }
            }
        }
    }

    public void GameOver()
    {
        if (isGameOver || isVictory) return;
        isGameOver = true;

        StopBackgroundMusic();

        if (gameOverSound != null)
        {
            AudioSource.PlayClipAtPoint(gameOverSound, GetListenerPosition(), 1f);
        }

        Time.timeScale = 0f;

        if (gameOverScoreText != null)
        {
            gameOverScoreText.text = "PUNTAJE: " + score;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void Victory()
    {
        if (isGameOver || isVictory) return;
        isVictory = true;

        StopBackgroundMusic();

        if (victorySound != null)
        {
            AudioSource.PlayClipAtPoint(victorySound, GetListenerPosition(), 1f);
        }

        Time.timeScale = 0f;

        if (victoryScoreText != null)
        {
            victoryScoreText.text = "PUNTAJE: " + score;
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
