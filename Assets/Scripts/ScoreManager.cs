using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public const string BestScoreKey = "DinoRunner.BestScore.v1";

    private const int PointsPerUnit = 2;
    private const int TrapClearBonus = 25;
    private const float SaveInterval = 4f;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private float distance;
    private float nextSaveTime;
    private int bestAtStart;
    private bool recordNeedsSave;
    private string recordKey;

    public int Score { get; private set; }
    public int BestScore { get; private set; }
    public int ObstaclesCleared { get; private set; }

    private void Start()
    {
        RunnerCourse course = GameManager.instance != null ? GameManager.instance.Course : null;
        recordKey = course != null ? course.BestScoreKey : BestScoreKey;
        bestAtStart = Mathf.Max(0, PlayerPrefs.GetInt(recordKey));
        BestScore = bestAtStart;
        nextSaveTime = Time.unscaledTime + SaveInterval;
        RefreshHud();
    }

    private void Update()
    {
        GameManager game = GameManager.instance;
        if (game == null || !game.gameStarted)
            return;

        distance += game.RunSpeed * Time.deltaTime;
        UpdateScore();

        if (recordNeedsSave && Time.unscaledTime >= nextSaveTime)
            SaveBest();
    }

    public void RecordTrapClear()
    {
        ObstaclesCleared++;
        UpdateScore();
    }

    public bool CompleteRun()
    {
        SaveBest();
        return Score > bestAtStart;
    }

    private void UpdateScore()
    {
        int updatedScore = Mathf.FloorToInt(distance * PointsPerUnit) + ObstaclesCleared * TrapClearBonus;
        if (updatedScore == Score)
            return;

        Score = updatedScore;
        if (Score > BestScore)
        {
            BestScore = Score;
            recordNeedsSave = true;
        }

        RefreshHud();
    }

    private void SaveBest()
    {
        if (!recordNeedsSave)
            return;

        PlayerPrefs.SetInt(recordKey, BestScore);
        PlayerPrefs.Save();
        recordNeedsSave = false;
        nextSaveTime = Time.unscaledTime + SaveInterval;
    }

    private void RefreshHud()
    {
        if (scoreText != null)
            scoreText.SetText("Score: {0}", Score);

        if (bestScoreText != null)
            bestScoreText.SetText("Best: {0}", BestScore);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveBest();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            SaveBest();
    }
}
