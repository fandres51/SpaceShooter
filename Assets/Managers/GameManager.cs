using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TMP_Text killsText;
    [SerializeField] TMP_Text timeText;

    [Header("Restart")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] float restartDelay = 1f;

    [Header("Limits")]
    [SerializeField] Transform bottomLimit;
    [SerializeField] Transform leftLimit;
    [SerializeField] Transform rightLimit;

    [Header("Difficulty")]
    [SerializeField] float timeToMaxDifficulty = 120f;
    [SerializeField] AnimationCurve difficultyCurve = AnimationCurve.Linear(0, 0, 1, 1);
    [SerializeField] float maxSpeedMultiplier = 2f;

    public float Difficulty
    {
        get
        {
            float progress = Mathf.Clamp01((Time.time - startTime) / timeToMaxDifficulty);
            return difficultyCurve.Evaluate(progress);
        }
    }

    public float SpeedMultiplier => Mathf.Lerp(1f, maxSpeedMultiplier, Difficulty);

    public float BottomLimitY => bottomLimit.position.y;
    public float LeftLimitX => leftLimit.position.x;
    public float RightLimitX => rightLimit.position.x;

    int enemiesKilled;
    float startTime;
    bool isGameOver;
    bool listeningForRestart;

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

    void OnDisable()
    {
        StopListeningForRestart();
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
        Time.timeScale = 0f;

        StartCoroutine(EnableRestartAfterDelay());
    }

    IEnumerator EnableRestartAfterDelay()
    {
        // Realtime: sigue contando aunque timeScale sea 0
        yield return new WaitForSecondsRealtime(restartDelay);

        move.action.Enable();
        shot.action.Enable();
        move.action.performed += OnRestartInput;
        shot.action.started += OnRestartInput;
        listeningForRestart = true;
    }

    void StopListeningForRestart()
    {
        if (!listeningForRestart) return;
        listeningForRestart = false;
        move.action.performed -= OnRestartInput;
        shot.action.started -= OnRestartInput;
    }

    void OnRestartInput(InputAction.CallbackContext ctx)
    {
        StopListeningForRestart();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}