using UnityEngine;
using System.Collections;
using TMPro; // NOWE: Wymagane do obs³ugi tekstu (jeœli u¿ywasz Legacy Text, zmieñ na UnityEngine.UI)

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
        public int spawnPointIndex = 0;
        public float timeBetweenSpawns = 1.0f;
    }

    [Header("Konfiguracja Fal")]
    public WaveDefinition[] waves;
    public float timeBetweenWaves = 2f;

    [Header("Referencje")]
    public Transform[] spawnPoints;
    public GameObject portal;

    [Header("UI - Komunikaty")] // NOWE SEKCJA
    public TextMeshProUGUI waveInfoText; // Przypisz tutaj obiekt Text z Canvasa
    public float textDuration = 3f;      // Jak d³ugo napis ma wisieæ na ekranie

    private int currentWaveIndex = 0;
    private int enemiesAlive = 0;
    private bool levelCompleted = false;
    private bool isWaitingForWave = false;

    void Awake()
    {
        if (instance == null) instance = this;
        isWaitingForWave = false;
        levelCompleted = false;
    }

    void Start()
    {
        if (portal != null) portal.SetActive(false);

        // NOWE: Na starcie wyczyœæ tekst, ¿eby nic nie wisia³o
        if (waveInfoText != null) waveInfoText.text = "";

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
        isWaitingForWave = true;

        yield return new WaitForSeconds(timeBetweenWaves);

        if (currentWaveIndex < waves.Length)
        {
            WaveDefinition currentWave = waves[currentWaveIndex];
            Debug.Log($"Start: {currentWave.waveName}");

            // --- NOWE: Wyœwietlanie komunikatu ---
            if (waveInfoText != null)
            {
                waveInfoText.text = $"{currentWave.waveName}\nKill all enemies!";
                // Odalamy korutynê, która wyczyœci tekst po czasie
                StartCoroutine(HideTextAfterDelay());
            }
            // -------------------------------------

            enemiesAlive = currentWave.enemyCount;

            StartCoroutine(SpawnWaveRoutine(currentWave));

            currentWaveIndex++;
            isWaitingForWave = false;
        }
        else
        {
            LevelComplete();
        }
    }

    // --- NOWE: Funkcja czyszcz¹ca tekst ---
    IEnumerator HideTextAfterDelay()
    {
        yield return new WaitForSeconds(textDuration);
        if (waveInfoText != null)
        {
            waveInfoText.text = "";
        }
    }

    IEnumerator SpawnWaveRoutine(WaveDefinition waveSettings)
    {
        if (waveSettings.spawnPointIndex >= spawnPoints.Length)
        {
            Debug.LogError($"Error in wave {waveSettings.waveName}: wrong index number!");
            yield break;
        }

        Transform selectedSpawnPoint = spawnPoints[waveSettings.spawnPointIndex];

        for (int i = 0; i < waveSettings.enemyCount; i++)
        {
            GameObject newEnemy = Instantiate(waveSettings.enemyPrefab, selectedSpawnPoint.position, Quaternion.identity);

            Entity enemyScript = newEnemy.GetComponent<Entity>();
            if (enemyScript != null)
            {
                enemyScript.SetupEnemy(waveSettings.enemyHealth);
            }

            yield return new WaitForSeconds(waveSettings.timeBetweenSpawns);
        }
    }

    public void EnemyDefeated()
    {
        if (levelCompleted) return;

        enemiesAlive--;
        if (enemiesAlive < 0) enemiesAlive = 0;

        if (enemiesAlive <= 0 && !isWaitingForWave)
        {
            StartCoroutine(StartNextWave());
        }
    }

    void LevelComplete()
    {
        if (levelCompleted) return;

        levelCompleted = true;
        Debug.Log("LEVEL COMPLETED!");

        // NOWE: Info o koñcu gry
        if (waveInfoText != null)
        {
            waveInfoText.text = "LEVEL COMPLETED!";
            // Tutaj nie czyszczê tekstu, niech wisi jako info o wygranej
        }

        if (portal != null) portal.SetActive(true);
    }
}