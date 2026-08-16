using System;
using System.IO;    
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    public EnemyData EnemyData => enemyData;//getter for enemyData


    [SerializeField] private Path currentPath;

    public static event Action<EnemyData> onEnemyEnd;
    public static event Action<Enemy> onEnemyDeath;

    private Vector3 aimPos;
    private int currentWaypoint;
    private float lives;
    private float maxLives;

    [SerializeField] private Transform healthBar;
    private Vector3 originalHealthScale;

    private bool isCounted = false;//avoid early waves
    private void Awake()
    {
        currentPath = GameObject.Find("Path").GetComponent<Path>();
        originalHealthScale = healthBar.localScale;//store original health bar scale
    }
    void OnEnable()
    {
        currentWaypoint = 0;
        aimPos = currentPath.GetPosition(currentWaypoint);
    }
    void Update()
    {
        if(isCounted) return;//if enemy is counted, don't move
        //move enemy to aimPos
        transform.position = Vector3.MoveTowards(transform.position, aimPos, enemyData.speed * Time.deltaTime);
        //renew aimPos if enemy reach aimPos
        if (Vector3.Distance(transform.position, aimPos) < 0.1f)
        {
            if (currentWaypoint < currentPath.wayPoints.Length - 1)
            {
                currentWaypoint++;
                aimPos = currentPath.GetPosition(currentWaypoint);
            }
            else
            {
                isCounted = true;
                onEnemyEnd?.Invoke(enemyData);
                gameObject.SetActive(false);
            }
        }
    }
    public void TakeDamage(float damage)
    {
        lives -= damage;
        lives = Math.Max(lives, 0);
        HandleHealthbarUpdate();
        if (lives <= 0)
        {
            isCounted = true;
            onEnemyDeath?.Invoke(this);
            gameObject.SetActive(false);
        }
    }
    private void HandleHealthbarUpdate()
    {
        float healthPercentage = lives / maxLives;//get percentage of health left (use maxLives for multiplier support)
        Vector3 newScale = originalHealthScale;
        newScale.x = originalHealthScale.x * healthPercentage;//scale health
        healthBar.localScale = newScale;//update health bar
    }
    public void HandleHealthMultiplier(float multiplier)
    {
        isCounted = false;//reset isCounted to false for new wave
        maxLives = enemyData.lives * multiplier;//apply multiplier to maxLives
        lives = maxLives;//reset lives to maxLives(true bar scale)
        HandleHealthbarUpdate();
    }
}
