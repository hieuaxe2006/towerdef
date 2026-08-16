using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndSceneController : MonoBehaviour
{
    [Header("UI Texts")]
    [SerializeField] private TMP_Text highestWaveText;
    [SerializeField] private TMP_Text highestKillText;
    [SerializeField] private TMP_Text waveClearedText;
    [SerializeField] private TMP_Text killText;

    [Header("Scene Names")]
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        // Load session stats & high scores from PlayerPrefs
        int lastWave = PlayerPrefs.GetInt("LastWave", 1);
        int lastKill = PlayerPrefs.GetInt("LastKill", 0);
        int highestWave = PlayerPrefs.GetInt("HighestWave", 1);
        int highestKill = PlayerPrefs.GetInt("HighestKill", 0);

        // Update UI Text Displays
        if (waveClearedText != null)
            waveClearedText.text = $"WAVES CLEARED: {lastWave}";

        if (killText != null)
            killText.text = $"KILLS: {lastKill}";

        if (highestWaveText != null)
            highestWaveText.text = $"HIGHEST WAVE: {highestWave}";

        if (highestKillText != null)
            highestKillText.text = $"HIGHEST KILLS: {highestKill}";
    }

    public void ReplayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}
