using System;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static event Action<int> onWaveChange;
    private float spawnTimer;

    [SerializeField] private WaveData[] waveDatas;
    private int currentWave = 0;//start from wave 1
    private WaveData currentWaveData => waveDatas[currentWave];//get current wave data
    [SerializeField] private Pooler orcPool;
    [SerializeField] private Pooler kaijuPool;
    [SerializeField] private Pooler dragonPool;
    [SerializeField] private Dictionary<EnemyType, Pooler> poolerDictionary;//list key: EnemyType, value: Pooler

    private int enemyCounter = 0;
    private int enemyRemoved;

    private float timeBetweenWaves = 2f;
    private float waveCooldown;
    private bool isWaveCooldown = false;
    private int waveCounter = 0;

    private void Awake()
    {
        //list pairs of EnemyType and Pooler
        poolerDictionary = new Dictionary<EnemyType, Pooler>
        {
            { EnemyType.Orc, orcPool },
            { EnemyType.Kaiju, kaijuPool },
            { EnemyType.Dragon, dragonPool }
        };
    }
    private void Start()
    {
        onWaveChange?.Invoke(currentWave);//invoke onWaveChange event
    }
    private void OnEnable()
    {
        Enemy.onEnemyEnd += HandleOnEnemyEnd;//subscribe to onEnemyEnd event
        Enemy.onEnemyDeath += HandleOnEnemyDeath;//subscribe to onEnemyDeath event
    }
    private void OnDisable()
    {
        Enemy.onEnemyEnd -= HandleOnEnemyEnd;//unsubscribe to onEnemyEnd event
        Enemy.onEnemyDeath -= HandleOnEnemyDeath;//unsubscribe to onEnemyDeath event
    }
    private void Update()
    {
        if(isWaveCooldown)//new wave
        {
            waveCooldown -= Time.deltaTime;
            if(waveCooldown <= 0f)
            {
                isWaveCooldown = false;
                currentWave = (currentWave + 1) % waveDatas.Length ;//increase wave
                waveCounter++;//increase waveCounter
                onWaveChange?.Invoke(waveCounter);//invoke onWaveChange event
                enemyCounter = 0;//reset enemyCounter
                enemyRemoved = 0;//reset enemyRemoved
                spawnTimer = 0f;//reset spawnTimer
            }
        }
        else//spawn
        {
            spawnTimer -= Time.deltaTime;//reduce spawnTimer by deltaTime
            if (spawnTimer <= 0f && enemyCounter < currentWaveData.enemyPerWave)//spawn if timer <=0 and enemy still available
            {
                SpawnEnemy();//spawn enemy
                spawnTimer = currentWaveData.waveRate;//reset spawnTimer by current wave rate
                enemyCounter++;//increase enemyCounter
            }
            //if enemyCounter >= enemyPerWave and be killed, go to next wave
            else if (enemyCounter >= currentWaveData.enemyPerWave && enemyRemoved >= currentWaveData.enemyPerWave)
            {
                waveCooldown = timeBetweenWaves;
                isWaveCooldown = true;//start wave cooldown
            }
        }
    }
    public void SpawnEnemy()
    {
        if(poolerDictionary.TryGetValue(currentWaveData.enemyType, out var pooler))//get pooler from dictionary
        {
            GameObject enemy = pooler.GetPooledObject();//get pooled object from pooler
            enemy.transform.position = transform.position;//set position of enemy to spawner position
            float healthMultiplier = 1 + (waveCounter * 0.1f);//increase health by 10% per wave
            Enemy enemyComponent = enemy.GetComponent<Enemy>();
            enemyComponent.HandleHealthMultiplier(healthMultiplier);//apply health multiplier
            enemy.SetActive(true);//activate enemy
        }
    }
    public void HandleOnEnemyEnd(EnemyData enemyData)
    {
        enemyRemoved++;//increase enemyRemoved
    }
    public void HandleOnEnemyDeath(Enemy enemy)
    {
        enemyRemoved++;//increase enemyRemoved
    }

}
