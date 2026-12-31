using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private bool isLoadingScene;

    public void PlayButton()
    {
        LoadScene("Dino Select");
    }

    public void PickDino(int index)
    {
        if (isLoadingScene)
            return;

        DinoSelection.Select(index);
        LoadScene("Level Select");
    }

    public void PickLevel(int index)
    {
        if (isLoadingScene)
            return;

        LevelSelection.Select(index);
        LoadScene("MainGame");
    }

    public void BackToDinoSelect()
    {
        LoadScene("Dino Select");
    }

    public void BackButton()
    {
        LoadScene("MainMenu");
    }

    public void QuitButton()
    {
        Application.Quit();
    }

    private void LoadScene(string sceneName)
    {
        if (isLoadingScene)
            return;

        isLoadingScene = true;
        SceneManager.LoadScene(sceneName);
    }
}
