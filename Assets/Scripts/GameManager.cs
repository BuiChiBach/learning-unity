using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    private int score = 0;
    private int totalEnemies;
    private bool gameOver = false;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;
        if (score >= totalEnemies)
        {
            WinGame();
        }
    }

    public void UpdateHealth(int health)
    {
        healthText.text = "Health: " + health;
    }

    void WinGame()
    {   
        if (gameOver) return;
        gameOver = true;
        winPanel.SetActive(true);
        Time.timeScale = 0f; // Pause the game
    }
    public void LoseGame()
    {   
        if (gameOver) return;
        gameOver = true;
        losePanel.SetActive(true);
        Time.timeScale = 0f; // Pause the game
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
