using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;



public class WaveSpawner : MonoBehaviour
{
    [Serializable]
    public class WaveData
    {
        public int WaveNumber = 1;
        public int enemyCount = 10;
        public int humanCount = 2;
        public float spawnRate = 1f;
    }

    [SerializeField] private WaveData[] waveData;
    [SerializeField] private float timeBTWWave = 5f;

    [Header("Spawn Chances")]
    [SerializeField, Range(0f, 1f)] private float bigEnemyChance = 0.1f;

    private int currentWave = 0;
    private float currentSpawnRate = 1f;
    private float waveTimer = 0f;
    private bool isSpawning = false;


    [SerializeField] private TextMeshProUGUI WaveText;

    [SerializeField] private Transform[] SpawnPoints;
    [SerializeField] private GameObject smallEnemyPrefab;
    [SerializeField] private GameObject bigEnemyPrefab;
    [SerializeField] private GameObject girlHumanPrefab;
    [SerializeField] private GameObject boyHumanPrefab;


    [SerializeField] private int minEnemyPoolObject = 10;
    [SerializeField] private int maxEnemyPoolObject = 50;
    [SerializeField] private int minHumanPoolObject = 5;
    [SerializeField] private int maxHumanPoolObject = 10;


    public IObjectPool<GameObject> smallEnemyPool;
    public IObjectPool<GameObject> bigEnemyPool;
    public IObjectPool<GameObject> girlHumanPool;
    public IObjectPool<GameObject> boyHumanPool;



    void Start()
    {
        smallEnemyPool = CreatePool(smallEnemyPrefab, minEnemyPoolObject, maxEnemyPoolObject);
        bigEnemyPool = CreatePool(bigEnemyPrefab, minEnemyPoolObject / 2, maxEnemyPoolObject / 2);
        girlHumanPool = CreatePool(girlHumanPrefab, minHumanPoolObject, maxHumanPoolObject);
        boyHumanPool = CreatePool(boyHumanPrefab, minHumanPoolObject, maxHumanPoolObject);

        waveTimer = timeBTWWave;
        UpdateWaveUI();

    }

    private IObjectPool<GameObject> CreatePool(GameObject prefab, int defaultCapacity, int maxSize)
    {
        return new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(prefab);
                obj.SetActive(false);
                return obj;
            },
            actionOnGet: obj => obj.SetActive(true),
            actionOnRelease: obj => obj.SetActive(false),
            actionOnDestroy: obj => Destroy(obj),
            collectionCheck: true,
            defaultCapacity: defaultCapacity,
            maxSize: maxSize
        );
    }



    void Update()
    {
        if (isSpawning)
        {
            return;
        }

        waveTimer -= Time.deltaTime;

        if (waveTimer <= 0f)
        {
            int waveIndex = Mathf.Min(currentWave, waveData.Length - 1);
            StartCoroutine(SpawnWave(waveData[waveIndex]));
        }
    }


    private IEnumerator SpawnWave(WaveData wave)
    {
        isSpawning = true;
        currentSpawnRate = wave.spawnRate;
        UpdateWaveUI();

        int enemiesSpawned = 0;
        int humansSpawned = 0;

        while (enemiesSpawned < wave.enemyCount || humansSpawned < wave.humanCount)
        {
            if (enemiesSpawned < wave.enemyCount)
            {
                SpawnEnemy();
                enemiesSpawned++;
            }

            if (humansSpawned < wave.humanCount)
            {
                SpawnHuman();
                humansSpawned++;
            }

            yield return new WaitForSeconds(currentSpawnRate);
        }

        currentWave++;
        waveTimer = timeBTWWave;
        isSpawning = false;
    }

    private void SpawnEnemy()
    {
        Debug.Log("Spawn enemey");

        Transform spawnPoint = SpawnPoints[UnityEngine.Random.Range(0, SpawnPoints.Length)];

        IObjectPool<GameObject> chosenPool = UnityEngine.Random.value < bigEnemyChance
            ? bigEnemyPool
            : smallEnemyPool;

        GameObject enemy = chosenPool.Get();
        enemy.GetComponent<Enemy>().Spawn(spawnPoint.position, spawnPoint.rotation, chosenPool);
    }

    private void SpawnHuman()
    {
        Debug.Log("Spawn human");
        Transform spawnPoint = SpawnPoints[UnityEngine.Random.Range(0, SpawnPoints.Length)];

        IObjectPool<GameObject> chosenPool = UnityEngine.Random.value < 0.5f
            ? girlHumanPool
            : boyHumanPool;

        GameObject human = chosenPool.Get();
        human.GetComponent<Human>().Spawn(spawnPoint.position, spawnPoint.rotation, chosenPool);
    }

    private void UpdateWaveUI()
    {

        int displayWaveNumber;
        if (currentWave < waveData.Length)
        {
            displayWaveNumber = waveData[currentWave].WaveNumber;
        }
        else
        {
            int lastIndex = waveData.Length - 1;
            displayWaveNumber = waveData[lastIndex].WaveNumber + (currentWave - lastIndex);
        }

        WaveText.text = "Wave " + displayWaveNumber;
    }
}