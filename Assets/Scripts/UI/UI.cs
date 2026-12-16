using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    public static UI instance;

    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject winPanel;
    [Space]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI killCountText;
    private float gameTimer;
    private int killCount;

    private void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Time.timeScale > 0f)
        {
            gameTimer += Time.deltaTime;
        }

        int minutes = Mathf.FloorToInt(gameTimer / 60);
        int seconds = Mathf.FloorToInt(gameTimer % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void EnableGameOverUi()
    {
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
    }

    public void EnableWinUI()
    {
        winPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        int sceneIndex = UnityEngine.SceneManagement.SceneManager
            .GetActiveScene().buildIndex;

        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneIndex);
    }

    public void addKillCount()
    {
        killCount++;
        killCountText.text = killCount.ToString();
    }
}
