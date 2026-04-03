using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.AI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject settingsPanel;
    public GameObject gameOverPanel;

    [Header("Settings")]
    public Slider volumeSlider;
    public TMP_Dropdown difficultyDropdown;
    public Slider enemyCountSlider;

    [Header("Enemies")]
    public NavMeshAgent[] enemies;

    [Header("Game Over")]
    public TextMeshProUGUI resultText;

    private float[] difficultySpeeds = { 0.5f, 2f, 3f };

    void Start()
    {
        
        if (PlayerPrefs.GetInt("skipMenu", 0) == 1)
        {
            PlayerPrefs.SetInt("skipMenu", 0);
            PlayGame();
        }
        else
        {
            ShowMenu();
        }

        volumeSlider.value = PlayerPrefs.GetFloat("volume", 1f);
        AudioListener.volume = volumeSlider.value;

        int savedDifficulty = PlayerPrefs.GetInt("difficulty", 0);
        difficultyDropdown.value = savedDifficulty;
        ApplyDifficulty(savedDifficulty);

        int savedEnemyCount = PlayerPrefs.GetInt("enemyCount", 1);
        enemyCountSlider.value = savedEnemyCount;
        ApplyEnemyCount(savedEnemyCount);
    }

    public void ShowMenu()
    {
        menuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void PlayGame()
    {
        menuPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        menuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        menuPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("volume", value);
    }

    public void OnDifficultyChanged(int index)
    {
        ApplyDifficulty(index);
        PlayerPrefs.SetInt("difficulty", index);
    }

    public void OnEnemyCountChanged(float value)
    {
        int count = Mathf.RoundToInt(value);
        ApplyEnemyCount(count);
        PlayerPrefs.SetInt("enemyCount", count);
    }

    private void ApplyDifficulty(int index)
    {
        foreach (var agent in enemies)
        {
            if (agent != null)
                agent.speed = difficultySpeeds[index];
        }
    }

    private void ApplyEnemyCount(int count)
{
    int currentDifficulty = PlayerPrefs.GetInt("difficulty", 0);
    float speed = difficultySpeeds[currentDifficulty];

    for (int i = 0; i < enemies.Length; i++)
    {
        if (enemies[i] != null)
        {
            enemies[i].gameObject.SetActive(i < count);
            enemies[i].speed = speed;
        }
    }
}

    public void ShowGameOver(bool isWin)
    {
        gameOverPanel.SetActive(true);
        if (resultText != null)
            resultText.text = isWin ? "You Win!" : "You Lose!";
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        PlayerPrefs.SetInt("skipMenu", 1);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // кнопка "Exit to menu" в ResultsPanel
    public void ExitToMenu()
    {
        PlayerPrefs.SetInt("skipMenu", 0);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}