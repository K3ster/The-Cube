using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public static WaveManager instance;

    [System.Serializable]
    public class WaveDefinition
    {
        public string waveName = "Fala 1";
        public GameObject enemyPrefab;
        public int enemyCount = 3;
        public int enemyHealth = 3;

        [Tooltip("Numer punktu z listy Spawn Points, z którego wyjd¹ wrogowie (0 to pierwszy, 1 to drugi itd.)")]
        public int spawnPointIndex = 0; // NOWOŒÆ: Wybór konkretnego punktu
        public float timeBetweenSpawns = 1.0f; // NOWOŒÆ: Odstêp czasu miêdzy wrogami w tej samej fali
    }

    [Header("Konfiguracja Fal")]
    public WaveDefinition[] waves;
    public float timeBetweenWaves = 2f;

    [Header("Referencje")]
    public Transform[] spawnPoints; // Tu wrzucasz swoje punkty (Empty Objects)
    public GameObject portal;

    private int currentWaveIndex = 0;
    private int enemiesAlive = 0;
    private bool levelCompleted = false;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        if (portal != null) portal.SetActive(false);
        if (waves.Length > 0)
        {
            StartCoroutine(StartNextWave());
        }
        else
        {
            Debug.LogError("Brak skonfigurowanych fal!");
        }
    }

    IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(timeBetweenWaves);

        if (currentWaveIndex < waves.Length)
        {
            WaveDefinition currentWave = waves[currentWaveIndex];
            Debug.Log($"Start: {currentWave.waveName}");

            enemiesAlive = currentWave.enemyCount;

            // Uruchamiamy proces spawnowania wrogów po kolei
            StartCoroutine(SpawnWaveRoutine(currentWave));

            currentWaveIndex++;
        }
        else
        {
            LevelComplete();
        }
    }

    // Ta funkcja teraz "dawkuje" wrogów, ¿eby nie spadali na siebie
    IEnumerator SpawnWaveRoutine(WaveDefinition waveSettings)
    {
        // Zabezpieczenie: sprawdzamy czy index punktu istnieje
        if (waveSettings.spawnPointIndex >= spawnPoints.Length)
        {
            Debug.LogError($"B³¹d w fali {waveSettings.waveName}: Wybra³eœ SpawnPoint {waveSettings.spawnPointIndex}, a masz tylko {spawnPoints.Length} punktów!");
            yield break;
        }

        Transform selectedSpawnPoint = spawnPoints[waveSettings.spawnPointIndex];

        for (int i = 0; i < waveSettings.enemyCount; i++)
        {
            // 1. Tworzymy wroga w wybranym punkcie
            GameObject newEnemy = Instantiate(waveSettings.enemyPrefab, selectedSpawnPoint.position, Quaternion.identity);

            // 2. Ustawiamy HP
            Entity enemyScript = newEnemy.GetComponent<Entity>();
            if (enemyScript != null)
            {
                enemyScript.SetupEnemy(waveSettings.enemyHealth);
            }

            // 3. Czekamy chwilê przed zrespieniem kolejnego (¿eby nie stali jeden w drugim)
            yield return new WaitForSeconds(waveSettings.timeBetweenSpawns);
        }
    }

    public void EnemyDefeated()
    {
        if (levelCompleted) return;

        enemiesAlive--;
        // Debug.Log("Zosta³o wrogów: " + enemiesAlive);

        if (enemiesAlive <= 0)
        {
            StartCoroutine(StartNextWave());
        }
    }

    void LevelComplete()
    {
        levelCompleted = true;
        Debug.Log("Poziom ukoñczony!");
        if (portal != null) portal.SetActive(true);
    }
}