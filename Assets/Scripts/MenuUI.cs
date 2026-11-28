using TMPro; // U¿ywaj TMPro dla tekstów
using UnityEngine;
using UnityEngine.UI;
using PixeLadder.EasyTransition;

public class MenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject saveSlotPanel;
    public GameObject levelSelectPanel;

    [Header("Level Buttons Info")]
    // Przypisz tu przyciski poziomów 1, 2, 3
    public Button[] levelButtons;
    // Przypisz tu teksty pod przyciskami (np. "Best: 12s | Last: 15s")
    public TextMeshProUGUI[] levelStatsTexts;
    [SerializeField] private TransitionEffect effect;

    private void Start()
    {
        // Na start pokazujemy wybór slotów, ukrywamy poziomy
        saveSlotPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
    }

    // Podepnij tê funkcjê pod przyciski Slot 1, Slot 2... (w on Click wpisz 1, 2 itd.)
    public void OnSaveSlotClicked(int slotIndex)
    {
        // 1. Za³aduj dane w managerze
        GameManager.instance.LoadGame(slotIndex);

        // 2. Prze³¹cz widok
        saveSlotPanel.SetActive(false);
        levelSelectPanel.SetActive(true);

        // 3. Odœwie¿ widok poziomów
        UpdateLevelUI();
    }

    public void OnBackButtonClicked()
    {
        saveSlotPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
    }

    private void UpdateLevelUI()
    {
        SaveData data = GameManager.instance.currentSaveData;

        // Pêtla po przyciskach poziomów (zak³adamy, ¿e masz 3 przyciski w tablicy)
        for (int i = 0; i < levelButtons.Length; i++)
        {
            // Pobieramy dane dla poziomu (i+1, bo poziomy liczymy od 1, a tablice od 0)
            // Ale w SaveData lista te¿ jest indeksowana od 0, wiêc po prostu data.levels[i]
            LevelData levelInfo = data.levels[i];

            if (levelInfo.isUnlocked)
            {
                levelButtons[i].interactable = true;

                // Formatowanie tekstu
                string best = levelInfo.bestTime == 0 ? "--" : FormatTime(levelInfo.bestTime);
                string last = levelInfo.lastTime == 0 ? "--" : FormatTime(levelInfo.lastTime);

                levelStatsTexts[i].text = $"Best: {best}\nLast: {last}";
            }
            else
            {
                levelButtons[i].interactable = false;
                levelStatsTexts[i].text = "LOCKED";
            }
        }
    }

    // Podepnij pod przyciski Level 1, Level 2... (jako parametr wpisz nazwê sceny)
    public void LoadLevelScene(string sceneName)
    {
        SceneTransitioner.Instance.LoadScene(sceneName, effect);
    }

    // Pomocnicza funkcja do ³adnego wyœwietlania czasu
    string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}