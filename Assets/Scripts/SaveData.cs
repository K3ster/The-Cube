using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public int levelID;
    public bool isUnlocked;
    public float bestTime;
    public float lastTime;

    public LevelData(int id, bool unlocked)
    {
        levelID = id;
        isUnlocked = unlocked;
        bestTime = 0f;
        lastTime = 0f;
    }
}

[System.Serializable]
public class SaveData
{
    public List<LevelData> levels;

    // Konstruktor domyœlny - tworzy nowy zapis
    public SaveData()
    {
        levels = new List<LevelData>();

        // Domyœlnie poziom 1 (ID 1) jest odblokowany, reszta zablokowana
        levels.Add(new LevelData(1, true));  // Poziom 1
        levels.Add(new LevelData(2, false)); // Poziom 2
        levels.Add(new LevelData(3, false)); // Poziom 3
    }
}