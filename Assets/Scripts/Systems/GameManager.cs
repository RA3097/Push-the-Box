using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public AudioSource audioSource;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip pushSound;
    public AudioClip goalSound;

    [Header("Goal Settings")]
    public int totalGoals = 0;
    private int currentGoals = 0;

    [Header("UI")]
    public TextMeshProUGUI goalText;
    public TextMeshProUGUI timerText;
    public GameObject winUI;
    public GameObject loseUI;
    public GameObject pauseUI;
    public Button winFirstButton;
    public Button loseFirstButton;

    [Header("Timer (Optional Lose Condition)")]
    public float timeLimit = 0f; // set to 0 if you don't want a timer
    private float currentTime;
    private bool gameEnded = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentTime = timeLimit;
        UpdateUI();

        if (winUI != null) winUI.SetActive(false);
        if (loseUI != null) loseUI.SetActive(false);
        if (pauseUI != null) pauseUI.SetActive(false);
    }

    void Update()
    {
        if (gameEnded)
            return;

        if (timeLimit > 0)
        {
            currentTime -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Ceil(currentTime).ToString();

            if (currentTime <= 0)
            {
                Lose();
            }
        }
    }
    public void PlayPushSound()
    {
        audioSource.PlayOneShot(pushSound);
    }

    public void PlayGoalSound()
    {
        audioSource.PlayOneShot(goalSound);
    }

    public void PlayWinSound()
    {
        audioSource.PlayOneShot(winSound);
    }

    public void PlayLoseSound()
    {
        audioSource.PlayOneShot(loseSound);
    }

    // 🎯 Called by GoalTile
    public void AddGoal()
    {
        currentGoals++;
        UpdateUI();
        CheckWin();
    }

    public void RemoveGoal()
    {
        currentGoals--;
        UpdateUI();
    }

    void CheckWin()
    {
        if (currentGoals >= totalGoals)
        {
            Win();
        }
    }

    void UpdateUI()
    {
        if (goalText != null)
        {
            goalText.text = "Boxes: " + currentGoals + " / " + totalGoals;
        }
    }
    public bool isGameOver()
    {
        return gameEnded;
    }

    void Win()
    {
        gameEnded = true;

        PlayWinSound();

        if (pauseUI != null)
            pauseUI.SetActive(false);

        if (winUI != null)
            winUI.SetActive(true);

        Time.timeScale = 0f;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(winFirstButton.gameObject);
    }

    void Lose()
    {
        gameEnded = true;

        PlayLoseSound();

        if (pauseUI != null)
            pauseUI.SetActive(false);

        if (loseUI != null)
            loseUI.SetActive(true);

        Time.timeScale = 0f;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(loseFirstButton.gameObject);
    }

    // 🔁 Restart Level
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 🔙 Back to Menu
    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        int current = SceneManager.GetActiveScene().buildIndex;
        int next = current + 1;

        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            SceneManager.LoadScene("MainMenu"); // or credits
    }
}
