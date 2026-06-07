using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Elemanları")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public TextMeshProUGUI winText;
    public GameObject finishEffectPrefab;

    private int score = 0;
    private bool gameOver = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (!gameOver)
        {
            score += Mathf.RoundToInt(Time.deltaTime * 5);
            UpdateScoreUI();
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Skor: " + score;
    }

    public void GameOver()
    {
        if (gameOver) return;
        gameOver = true;
        StartCoroutine(ShowGameOverAfterDelay());
    }

    System.Collections.IEnumerator ShowGameOverAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        Time.timeScale = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
            gameOverText.text = "Oyun Bitti!\nSkor: " + score;
    }

    public void WinGame()
{
    if (gameOver) return;
    gameOver = true;

    // Hemen durdur
    Time.timeScale = 0.3f;

    GameObject playerObj = GameObject.FindWithTag("Player");
    if (playerObj != null)
    {
        PlayerController pc = playerObj.GetComponent<PlayerController>();
        if (pc != null) pc.isAlive = false;

        if (finishEffectPrefab != null)
        {
            Vector3 effectPos = playerObj.transform.position;
            effectPos.y = 1.5f;
            GameObject fx = Instantiate(finishEffectPrefab, effectPos, Quaternion.identity);
            Destroy(fx, 3f);
        }
    }

    StartCoroutine(ShowWinAfterDelay());
}

System.Collections.IEnumerator ShowWinAfterDelay()
{
    yield return new WaitForSecondsRealtime(1.5f);
    Time.timeScale = 0f;

    if (winPanel != null)
        winPanel.SetActive(true);

    if (winText != null)
        winText.text = "Tebrikler!\nSkor: " + score;
}

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}