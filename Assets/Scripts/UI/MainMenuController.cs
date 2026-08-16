using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Optional High Score Display")]
    [SerializeField] private TMP_Text highestWaveText;
    [SerializeField] private TMP_Text highestKillText;

    [Header("Scene Names")]
    [SerializeField] private string gameSceneName = "SampleScene";

    private void Start()
    {
        // Load and display highest stats on Main Menu if text assigned
        int highestWave = PlayerPrefs.GetInt("HighestWave", 0);
        int highestKill = PlayerPrefs.GetInt("HighestKill", 0);

        if (highestWaveText != null)
            highestWaveText.text = $"BEST WAVE: {highestWave}";

        if (highestKillText != null)
            highestKillText.text = $"BEST KILLS: {highestKill}";
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}
