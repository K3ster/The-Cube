using UnityEngine;
using System.IO; // Potrzebne do plików
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // Tu trzymamy aktualnie za³adowane dane
    public SaveData currentSaveData;

    // Który slot aktualnie wybraliœmy (1, 2, 3 lub 4)
    public int currentSlotIndex = 1;

    private void Awake()
    {
        // Singleton - zapewnia, ¿e jest tylko jeden GameManager i nie ginie
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- SYSTEM ZAPISU I ODCZYTU ---

    public void LoadGame(int slotIndex)
    {
        currentSlotIndex = slotIndex;
        string path = Application.persistentDataPath + "/savefile_" + slotIndex + ".json";

        if (File.Exists(path))
        {
            // Plik istnieje - wczytujemy
            string json = File.ReadAllText(path);
            currentSaveData = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("Wczytano slot: " + slotIndex);
        }
        else
        {
            // Plik nie istnieje - tworzymy nowy czysty zapis
            currentSaveData = new SaveData();
            SaveGame(); // Od razu zapisujemy ten nowy plik
            Debug.Log("Stworzono nowy zapis dla slotu: " + slotIndex);
        }
    }

    public void SaveGame()
    {
        if (currentSaveData == null) return;

        string path = Application.persistentDataPath + "/savefile_" + currentSlotIndex + ".json";
        string json = JsonUtility.ToJson(currentSaveData, true);

        File.WriteAllText(path, json);
        Debug.Log("Zapisano grê w slocie: " + currentSlotIndex);
    }

    // --- LOGIKA POZIOMÓW ---

    public void CompleteLevel(int levelID, float timeScore)
    {
        // ZnajdŸ dane dla tego poziomu
        // Uwaga: zak³adam, ¿e levelID 1 jest na indeksie 0 listy
        LevelData level = currentSaveData.levels.Find(x => x.levelID == levelID);

        if (level != null)
        {
            // Aktualizuj ostatni czas
            level.lastTime = timeScore;

            // Aktualizuj najlepszy czas (jeœli jest 0 to znaczy ¿e pierwszy raz gramy)
            if (level.bestTime == 0 || timeScore < level.bestTime)
            {
                level.bestTime = timeScore;
            }
        }

        // Odblokuj nastêpny poziom (jeœli istnieje)
        LevelData nextLevel = currentSaveData.levels.Find(x => x.levelID == levelID + 1);
        if (nextLevel != null)
        {
            nextLevel.isUnlocked = true;
        }

        // Zapisz zmiany na dysku!
        SaveGame();
    }
}