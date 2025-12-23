using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    [Header("Prefabs & References")]
    public Brick BrickPrefab;
    public Rigidbody Ball;

    [Header("UI")]
    public Text BestScoreText;
    public Text CurrentScoreText;
    public GameObject GameOverText;

    [Header("Game Settings")]
    public int LineCount = 6;

    private bool m_Started = false;
    private bool m_GameOver = false;
    private int m_Points;

    private int bestScore;
    private string bestPlayerName;

    void Start()
    {
        // Load best score & name from PlayerDataManager
        bestScore = PlayerDataManager.Instance.BestScore;
        bestPlayerName = PlayerDataManager.Instance.BestPlayerName;

        // If no best score saved yet, use default
        if (string.IsNullOrEmpty(bestPlayerName))
        {
            bestPlayerName = "Player";
        }

        UpdateBestScoreText();
        UpdateCurrentScoreText();

        SpawnBricks();

        // Deselect any UI so input works
        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    private void Update()
    {
        // Launch the ball
        if (!m_Started && Input.GetKeyDown(KeyCode.Space))
        {
            m_Started = true;
            LaunchBall();
        }

        // Restart after Game Over
        if (m_GameOver && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void SpawnBricks()
    {
        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        int[] pointCountArray = { 1, 1, 2, 2, 5, 5 };

        for (int i = 0; i < LineCount; i++)
        {
            for (int x = 0; x < perLine; x++)
            {
                Vector3 pos = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                Brick brick = Instantiate(BrickPrefab, pos, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void LaunchBall()
    {
        float randomDirection = Random.Range(-1.0f, 1.0f);
        Vector3 forceDir = new Vector3(randomDirection, 1, 0).normalized;

        Ball.transform.SetParent(null);
        Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
    }

    private void AddPoint(int point)
    {
        m_Points += point;
        UpdateCurrentScoreText();
    }

    private void UpdateCurrentScoreText()
    {
        if (CurrentScoreText != null)
            CurrentScoreText.text = $"Score : {m_Points}";
    }

    private void UpdateBestScoreText()
    {
        if (BestScoreText != null)
            BestScoreText.text = $"Best Score : {bestPlayerName} : {bestScore}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);

        // Only update best score if player beats it
        if (m_Points > bestScore)
        {
            bestScore = m_Points;
            bestPlayerName = PlayerDataManager.Instance.PlayerName; // current player

            PlayerDataManager.Instance.SaveBestScore(bestScore, bestPlayerName);
            UpdateBestScoreText();
        }
    }
}
