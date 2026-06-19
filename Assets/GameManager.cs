using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("Счётчик убийств")]
    public Text killCountText;
    private int killCount = 0;

    [Header("Экран Game Over")]
    public GameObject gameOverPanel;
    public Text finalScoreText;

    public int winKills = 20;   

    [Header("win Panel")]
    public GameObject winPanel;
    public Text winText;

    [Header("Настройки волн")]
    public int maxWaves = 5; // после скольких волн победа
    private int waveCount = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Настройка панели Game Over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);

            Button restartBtn = gameOverPanel.GetComponentInChildren<Button>();
            if (restartBtn != null)
            {
                restartBtn.onClick.AddListener(RestartGame);
            }               
        }

        if (winPanel != null)
        {
            winPanel.SetActive(false);

            Button winRestartBtn = winPanel.GetComponentInChildren<Button>();

            if (winRestartBtn != null)
            {
                winRestartBtn.onClick.AddListener(RestartGame);
            }


        }
        
        UpdateKillUI();
    }

    void WinGame()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        Time.timeScale = 0f;

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "YOU WIN!";
        }
    }

    private void KillBust()
    {
        NewEmptyCSharpScript1 player = FindAnyObjectByType<NewEmptyCSharpScript1>();

        if (player != null) 
        {
            player.maxHealth += 20; 
            player.speed += 15;
            player.normalSpeed += 5;
            player.meleeDamage += 5;
            Debug.Log($"Волна пройдена! Убийств: {killCount}. Характеристики увеличены. speed: {player.speed} damage: {player.meleeDamage} Hp: {player.maxHealth}");
        }
    }
        
    public void AddKill()
    {
        killCount++;
        UpdateKillUI();

        if (killCount % winKills == 0)
        {
            waveCount++; 
            KillBust();

            if (waveCount >= maxWaves) 
            {
                WinGame();
            }
        }
    }

    private void UpdateKillUI()
    {
        if (killCountText != null)
        {
            killCountText.text = "Kills: " + killCount;
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Всего убито врагов: " + killCount;

        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
