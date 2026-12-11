using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] GameObject gameOverScreen, winText;

    public bool won;

    [SerializeField] TextMeshProUGUI scoreText, scoreToWinText;

    PlayerMovement player;
    float currentScore;

    [SerializeField] float scoreToWin = 1500;

    void Awake()
    {
        instance = this;
        player = FindAnyObjectByType<PlayerMovement>();
        gameOverScreen.SetActive(false);
        winText.SetActive(false);
        scoreToWinText.text = scoreToWin.ToString() + " score to win.";
    }

    private void Update()
    {
        currentScore = Mathf.Lerp(currentScore, (player.size - 1) * 100, 2 * Time.deltaTime);
        scoreText.text = currentScore.ToString("N0");

        if (!won && currentScore >= scoreToWin)
        {
            won = true;
            winText.SetActive(true);
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (won) RestartLevel();
        }

    }



    public void OnPlayerDeath()
    {
        gameOverScreen.SetActive(true);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(0);
    }
}
