using System;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float enemyStartSpawnRate = 3f;
    [SerializeField] private float enemyMinSpawnRate = 0.4f;
    [SerializeField] private float enemySpeedUpRate = 0.05f;
    private float currentEnemySpawnRate;
    private float lastEnemySpawnTime = 0;

    [SerializeField] private float HumanStartSpawnRate = 6f;
    [SerializeField] private float HumanMinSpawnRate = 1.5f;
    [SerializeField] private float HumanSpeedUpRate = 0.03f;
    private float currentHumanSpawnRate;
    private float lastHumanSpawnTime = 0;

    [SerializeField] private Transform[] SpawnPoints;
    [SerializeField] private GameObject EnemyPrefab;
    [SerializeField] private GameObject HumanPrefab;

    [SerializeField] private int minEnemyPoolObject = 10;
    [SerializeField] private int maxEnemyPoolObject = 50;

    [SerializeField] private int minHumanPoolObject = 5;
    [SerializeField] private int maxHumanPoolObject = 10;

    public IObjectPool<GameObject> enemyPool;
    public IObjectPool<GameObject> humanPool;

    void Start()
    {
        enemyPool = new ObjectPool<GameObject>(PoolEnemeyCreate, PoolEnemyGet, PoolEnemyRelase, PoolEnemyOnDestroy, true, minEnemyPoolObject, maxEnemyPoolObject);
        humanPool = new ObjectPool<GameObject>(PoolHumanCreate, PoolHumanGet, PoolHumanRelease, PoolHumanOnDestroy, true, minHumanPoolObject, maxHumanPoolObject);

        currentEnemySpawnRate = enemyStartSpawnRate;

        currentHumanSpawnRate = HumanStartSpawnRate;

        lastEnemySpawnTime = Time.time + currentEnemySpawnRate;
        lastHumanSpawnTime = Time.time + currentHumanSpawnRate;
    }



    void Update()
    {
        currentEnemySpawnRate = Mathf.Max(enemyMinSpawnRate, currentEnemySpawnRate - enemySpeedUpRate * Time.deltaTime);
        currentHumanSpawnRate = Mathf.Max(HumanMinSpawnRate, currentHumanSpawnRate - HumanSpeedUpRate * Time.deltaTime);

        if (Time.time >= lastEnemySpawnTime)
        {
            Enemy enemy = enemyPool.Get().GetComponent<Enemy>();
            Transform spawnpoint = SpawnPoints[Random.Range(0, SpawnPoints.Length)];
            // enemy.Spawn(spawnpoint.position, spawnpoint.rotation, this);
            lastEnemySpawnTime = Time.time + currentEnemySpawnRate;
        }
        if (Time.time >= lastHumanSpawnTime)
        {
            Human human = humanPool.Get().GetComponent<Human>();
            Transform spawnpoint = SpawnPoints[Random.Range(0, SpawnPoints.Length)];
            // human.Spawn(spawnpoint.position, spawnpoint.rotation, this);
            lastHumanSpawnTime = Time.time + currentHumanSpawnRate;
        }
    }

    private void PoolHumanRelease(GameObject human)
    {
        human.SetActive(false);
    }

    private void PoolHumanOnDestroy(GameObject human)
    {
        Destroy(human);
    }

    private void PoolHumanGet(GameObject human)
    {
        human.SetActive(true);
    }

    private GameObject PoolHumanCreate()
    {
        GameObject human = Instantiate(HumanPrefab);
        human.SetActive(false);
        return human;
    }

    private void PoolEnemyOnDestroy(GameObject enemy)
    {
        Destroy(enemy);
    }

    private void PoolEnemyRelase(GameObject enemy)
    {
        enemy.SetActive(false);
    }

    private void PoolEnemyGet(GameObject enemy)
    {
        enemy.SetActive(true);
    }

    private GameObject PoolEnemeyCreate()
    {
        GameObject enemy = Instantiate(EnemyPrefab);
        enemy.SetActive(false);
        return enemy;
    }
}