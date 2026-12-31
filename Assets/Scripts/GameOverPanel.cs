using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScore;
    [SerializeField] private TMP_Text bestScore;
    [SerializeField] private GameObject newBestLabel;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button changeLevelButton;
    [SerializeField] private Button mainMenuButton;

    private bool leaving;

    private void Start()
    {
        GameManager game = GameManager.instance;
        if (game != null)
        {
            finalScore.SetText("Score: {0}", game.FinalScore);
            bestScore.SetText("Best: {0}", game.FinalBestScore);
            newBestLabel.SetActive(game.IsNewBest);
        }

        retryButton.onClick.AddListener(Retry);
        changeLevelButton.onClick.AddListener(ChangeLevel);
        mainMenuButton.onClick.AddListener(ReturnToMenu);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            Retry();
        else if (Input.GetKeyDown(KeyCode.Escape))
            ReturnToMenu();
    }

    private void Retry()
    {
        if (leaving || GameManager.instance == null)
            return;

        leaving = true;
        GameManager.instance.RestartGame();
    }

    private void ReturnToMenu()
    {
        if (leaving || GameManager.instance == null)
            return;

        leaving = true;
        GameManager.instance.ReturnToMenu();
    }

    private void ChangeLevel()
    {
        if (leaving || GameManager.instance == null)
            return;

        leaving = true;
        GameManager.instance.ReturnToLevelSelect();
    }
}
