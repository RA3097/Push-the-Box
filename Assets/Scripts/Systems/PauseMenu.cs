using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI; 
using UnityEngine.EventSystems;
using System.Collections;   

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseUI;
    public Button pauseFirstButton;

    private bool isPaused = false;
    private PlayerInput inputActions;
    public GameObject winUI;
    public GameObject loseUI;

    void Awake()
    {
        inputActions = new PlayerInput();
    }

    void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Pause.started += TogglePause;
    }

    void OnDisable()
    {
        inputActions.Player.Pause.started -= TogglePause;
        inputActions.Disable();
    }

    void TogglePause(InputAction.CallbackContext context)
    {
        if (GameManager.instance != null && GameManager.instance.isGameOver())
            return;

        if (isPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        StartCoroutine(SelectPauseButton());
    }

    public void Resume()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    IEnumerator SelectPauseButton()
    {
        yield return null; // wait one frame

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(pauseFirstButton.gameObject);
    }
}
