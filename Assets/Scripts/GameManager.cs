using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Min(0f)]
    public float endScreenDelay = 2f;

    public GameObject winMenu;
    public GameObject loseMenu;
    public TMP_Text obstaclesHitText;
    public MusicPlayer musicPlayer;
    [Min(0)]
    public int obstacleHitLimit = 5;
    public int endScore = 10;
    public string mainMenuSceneName = "MainMenu";
    public string nextLevelSceneName;

    private int obstaclesHit;
    private bool endScreenScheduled;
    private bool resultScreenShown;

    private void OnEnable()
    {
        Store.endLevel += OnLevelEnded;
    }

    private void OnDisable()
    {
        Store.endLevel -= OnLevelEnded;
    }

    private void Start()
    {
        if (winMenu != null)
            winMenu.SetActive(false);
        if (loseMenu != null)
            loseMenu.SetActive(false);

        if (ScoreManager.instance != null && ScoreManager.instance.gameManager == null)
            ScoreManager.instance.gameManager = this;

        obstaclesHit = 0;
        if (obstaclesHitText == null)
        {
            Debug.LogError("Assign the obstacles-hit text in the Inspector.", this);
        }
        else
        {
            UpdateObstaclesHitText();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) && !resultScreenShown)
        {
            if (musicPlayer == null)
            {
                Debug.LogError("Assign the MusicPlayer in the Inspector.", this);
                return;
            }

            musicPlayer.EndSong();
        }
    }

    private void OnLevelEnded()
    {
        if (endScreenScheduled || resultScreenShown)
        {
            return;
        }

        endScreenScheduled = true;
        StartCoroutine(ShowEndScreenAfterDelay());
    }

    private IEnumerator ShowEndScreenAfterDelay()
    {
        yield return new WaitForSecondsRealtime(endScreenDelay);
        EndScreen();
    }

    public void EndScreen()
    {
        ShowResultScreen(ScoreManager.score > endScore);
    }

    public void RegisterObstacleHit()
    {
        if (resultScreenShown)
            return;

        obstaclesHit++;
        UpdateObstaclesHitText();
        Debug.Log(obstaclesHit);
        if (obstaclesHit > obstacleHitLimit)
            ShowResultScreen(false);
    }

    private void UpdateObstaclesHitText()
    {
        if (obstaclesHitText != null)
            obstaclesHitText.text = "Obstacles Hit: " + obstaclesHit;
    }

    private void ShowResultScreen(bool won)
    {
        if (resultScreenShown)
            return;

        GameObject resultMenu = won ? winMenu : loseMenu;
        if (resultMenu == null)
        {
            Debug.LogError(won
                ? "Assign the win menu in the Inspector."
                : "Assign the lose menu in the Inspector.", this);
            return;
        }

        resultScreenShown = true;
        if (winMenu != null)
            winMenu.SetActive(won);
        if (loseMenu != null)
            loseMenu.SetActive(!won);
        if (musicPlayer == null)
        {
            Debug.LogError("Assign the MusicPlayer in the Inspector.", this);
        }
        else
        {
            musicPlayer.EndSong();
        }

        Time.timeScale = 0f;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        ResetScore();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        ResetScore();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        if (string.IsNullOrWhiteSpace(nextLevelSceneName))
        {
            Debug.LogError("Set the next level scene name in the Inspector.", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelSceneName);
    }

    private void ResetScore()
    {
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetScore();
        }
        else
        {
            ScoreManager.score = 0;
        }
    }
}
