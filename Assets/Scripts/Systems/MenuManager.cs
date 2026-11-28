using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    public string LevelSceneName = "Level";
    public string menuSceneName = "Menu";
    public string NextLevelScene = "Next Level";

    public void StartGame()
    {
        Time.timeScale = 1f; // Ensure time scale is reset to normal
        SceneManager.LoadScene(LevelSceneName);
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; // Ensure time scale is reset to normal
        SceneManager.LoadScene(LevelSceneName);
    }
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game exited."); // This will only show in the editor
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f; // Ensure time scale is reset to normal
        SceneManager.LoadScene(menuSceneName);
    }
    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(NextLevelScene);
    }

}
