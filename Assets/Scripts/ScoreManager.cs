using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public GameManager gameManager;
    public Store store;
    public int testScore = 0;
    public static int score = 0;

    private TMP_Text scoreText;

    void OnStartLevel()
    {
        if (testScore > 0)
        {
            score = testScore;
            UpdateScore();
        }
    }

    private void Awake()
    {
        
        
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Store.startLevel += OnStartLevel;
        Store.successEvent += OnSlideInputEvent;

        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (instance == this)
            Store.successEvent += OnSlideInputEvent;
    }

    private void OnDisable()
    {
        Store.successEvent -= OnSlideInputEvent;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public void OnSlideInputEvent()
    {
        IncreaseScore();
    }
    
    public void SetScoreText(TMP_Text newText)
    {
        scoreText = newText;
        UpdateScore();
    }

    public void IncreaseScore()
    {
        score++;
        UpdateScore();
    }

    public void ResetScore()
    {
        score = Mathf.Max(0, testScore);
        UpdateScore();
    }

    public void DecreaseScore()
    {
        score = Mathf.Max(0, score - 4);
        Debug.Log("New Score: " + score);
        UpdateScore();

        if (gameManager == null)
        {
            Debug.LogError("GameManager is not assigned in the ScoreManager Inspector.", this);
            return;
        }

        gameManager.RegisterObstacleHit();
    }

    public void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
