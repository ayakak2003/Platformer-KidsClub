using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Lectures 7 and 8: coins, game over, win, restart (button), sounds
public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public TextMeshProUGUI coinText;
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public TextMeshProUGUI winCoinsText;

    public AudioClip coinSound;
    public AudioClip loseSound;
    public AudioClip winSound;

    private AudioSource audioSource;
    private int coins = 0;
    private bool isGameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        audioSource = GetComponent<AudioSource>();
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
        UpdateCoinText();
    }

    public void AddCoin(int amount)
    {
        if (isGameOver)
        {
            return;
        }

        coins += amount;
        UpdateCoinText();
        audioSource.PlayOneShot(coinSound);
    }

    void UpdateCoinText()
    {
        coinText.text = coins.ToString();
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        audioSource.PlayOneShot(loseSound);
    }

    public void WinGame()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        Time.timeScale = 0f;
        winCoinsText.text = "Coins: " + coins;
        winPanel.SetActive(true);
        audioSource.PlayOneShot(winSound);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
