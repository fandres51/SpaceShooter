using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TMP_Text killsText;
    [SerializeField] TMP_Text timeText;

    int enemiesKilled;
    float startTime;
    bool isGameOver;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        startTime = Time.time;
        gameOverPanel.SetActive(false);
    }

    public void AddKill()
    {
        if (!isGameOver) enemiesKilled++;
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        float duration = Time.time - startTime;
        int minutes = (int)(duration / 60f);
        int seconds = (int)(duration % 60f);

        killsText.text = $"Naves eliminadas: {enemiesKilled}";
        timeText.text = $"Tiempo: {minutes:00}:{seconds:00}";

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // congela enemigos, disparos y el spawner
    }
}