using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private const string GameOverScene = "GameOver";
    private const float BaseObstacleSpeed = 5f;
    private const float SecondsToTopSpeed = 60f;

    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private RunnerCourse[] courses;

    private float runTime;

    public static GameManager instance { get; private set; }
    public bool gameStarted { get; private set; }
    public bool gameOver { get; private set; }
    public int FinalScore { get; private set; }
    public int FinalBestScore { get; private set; }
    public bool IsNewBest { get; private set; }
    public RunnerCourse Course { get; private set; }
    public float RunSpeed => Course == null ? BaseObstacleSpeed :
        Mathf.Lerp(Course.StartingSpeed, Course.TopSpeed, runTime / SecondsToTopSpeed);
    public float SpeedMultiplier => RunSpeed / BaseObstacleSpeed;

    private void Awake()
    {
        instance = this;
        if (courses != null && courses.Length > 0)
            Course = courses[Mathf.Clamp(LevelSelection.SelectedIndex, 0, courses.Length - 1)];

        Time.timeScale = 1f;
        gameStarted = true;
    }

    private void Update()
    {
        if (gameStarted)
            runTime += Time.deltaTime;
    }

    public void RecordTrapClear()
    {
        if (gameStarted)
            scoreManager.RecordTrapClear();
    }

    public void GameOver()
    {
        if (!gameStarted)
            return;

        FinalScore = scoreManager.Score;
        FinalBestScore = scoreManager.BestScore;
        IsNewBest = scoreManager.CompleteRun();
        gameStarted = false;
        gameOver = true;
        Time.timeScale = 0f;
        SceneManager.LoadSceneAsync(GameOverScene, LoadSceneMode.Additive);
    }

    public void RestartGame()
    {
        LoadScene("MainGame");
    }

    public void ReturnToMenu()
    {
        LoadScene("MainMenu");
    }

    public void ReturnToLevelSelect()
    {
        LoadScene("Level Select");
    }

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        if (instance != this)
            return;

        instance = null;
        Time.timeScale = 1f;
    }
}
