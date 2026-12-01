using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject gameOverPanel;
    public void GameOver()
    {
        Time.timeScale = 0f; // Pausa el juego
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Muestra el panel de Game Over
        }
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; // Reanuda el juego
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Recarga la escena actual
    }
    void Awake(){
        Instance=this;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
