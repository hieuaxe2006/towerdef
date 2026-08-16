using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static Action<int> onLivesChange;
    public static Action<int> onPointChange;
    public static Action<int> onSpeedChange;
    public static Action<int> onKillChange;
    public int lives = 10;
    public int pointReward = 50;
    public int killCount = 0;
    private int currentWaveCount = 1;
    private bool isGameOver = false;

    private int[] speedOptions = { 1, 2, 3 };
    private int currentSpeedIndex = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    private void Start()
    {
        // Ensure starting points = 50 if inspector had 0
        if (pointReward < 50) pointReward = 50;

        Time.timeScale = 1f;// reset speed to normal at start
        onLivesChange?.Invoke(lives); 
        onPointChange?.Invoke(pointReward);
        onKillChange?.Invoke(killCount);
        onSpeedChange?.Invoke(1);
    }
    private void OnEnable()
    {
        Enemy.onEnemyEnd += handleEnemyReachedEnd;
        Enemy.onEnemyDeath += handleEnemyDeath;
        Spawner.onWaveChange += handleWaveChange;
    }
    private void OnDisable()
    {
        Enemy.onEnemyEnd -= handleEnemyReachedEnd;
        Enemy.onEnemyDeath -= handleEnemyDeath;
        Spawner.onWaveChange -= handleWaveChange;
    }
    private void handleWaveChange(int wave)
    {
        currentWaveCount = wave + 1;// Convert 0-indexed wave to 1-indexed count
    }
    private void handleEnemyReachedEnd(EnemyData enemyData)
    {
        lives = Math.Max(0, lives - enemyData.damage);//no below 0
        onLivesChange?.Invoke(lives);

        if (lives <= 0 && !isGameOver)
        {
            TriggerEndGame();
        }
    }
    private void handleEnemyDeath(Enemy enemy)
    {
        killCount++;
        onKillChange?.Invoke(killCount);
        addReward((int)enemy.EnemyData.pointReward);//EnemyData is getter of enemyData
    }
    public void TriggerEndGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        // Save Last Session Stats
        PlayerPrefs.SetInt("LastWave", currentWaveCount);
        PlayerPrefs.SetInt("LastKill", killCount);

        // Save Highest Wave
        int highestWave = PlayerPrefs.GetInt("HighestWave", 1);
        if (currentWaveCount > highestWave)
        {
            PlayerPrefs.SetInt("HighestWave", currentWaveCount);
        }

        // Save Highest Kill
        int highestKill = PlayerPrefs.GetInt("HighestKill", 0);
        if (killCount > highestKill)
        {
            PlayerPrefs.SetInt("HighestKill", killCount);
        }

        PlayerPrefs.Save();

        Time.timeScale = 1f;// Reset speed before changing scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("EndScene");
    }
    private void addReward(int point)
    {
        pointReward += point;
        onPointChange?.Invoke(pointReward);
    }
    // Spend points to buy tower, return true if enough
    public bool SpendPoints(int amount)
    {
        if (pointReward >= amount)
        {
            pointReward -= amount;
            onPointChange?.Invoke(pointReward);
            return true;
        }
        return false;
    }
    // Direct speed control (e.g. 1, 2, 3)
    public void SetSpeed(int multiplier)
    {
        multiplier = Mathf.Clamp(multiplier, 1, 3);
        Time.timeScale = multiplier;
        onSpeedChange?.Invoke(multiplier);
    }
    // Toggle speed x1 -> x2 -> x3 -> x1
    public void ToggleSpeed()
    {
        currentSpeedIndex = (currentSpeedIndex + 1) % speedOptions.Length;
        SetSpeed(speedOptions[currentSpeedIndex]);
    }
}
