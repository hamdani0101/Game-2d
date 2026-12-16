using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private float gameTime = 120f; // 2 menit
    [SerializeField] private TextMeshProUGUI timerText;

    private bool gameEnded = false;

    void Update()
    {
        if (gameEnded)
            return;

        gameTime -= Time.deltaTime;

        if (gameTime <= 0)
        {
            gameTime = 0;
            WinGame();
        }

        int minutes = Mathf.FloorToInt(gameTime / 60);
        int seconds = Mathf.FloorToInt(gameTime % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void WinGame()
    {
        gameEnded = true;

        Debug.Log("YOU WIN!");

        Time.timeScale = 0f;

        UI.instance.EnableWinUI();
    }
}