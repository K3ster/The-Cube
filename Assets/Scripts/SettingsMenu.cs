using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro; // Potrzebne do Dropdowna z TextMeshPro
using System.Collections.Generic; // Potrzebne do list

public class SettingsMenu : MonoBehaviour
{
    [Header("Referencje UI")]
    public AudioMixer audioMixer;
    public TMP_Dropdown graphicsDropdown; // Tu przeciπgnij swÛj Dropdown
    public Slider volumeSlider;
    public void Button_EndGame()
    {
        Application.Quit();
        Debug.Log("Game has been exited.");
    }
    public void Button_MenuGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }
    void Start()
    {
        // --- 1. OBS£UGA GRAFIKI (Automatyczna) ---
        // Pobieramy nazwy poziomÛw z Unity (Low, Medium, High...)
        string[] names = QualitySettings.names;

        // Czyúcimy opcje, ktÛre sπ w dropdownie "na brudno"
        graphicsDropdown.ClearOptions();

        // Zamieniamy tablicÍ na listÍ, bo Dropdown przyjmuje listÍ
        List<string> options = new List<string>(names);

        // Wrzucamy opcje do UI
        graphicsDropdown.AddOptions(options);

        // Ustawiamy aktywnπ opcjÍ na takπ, jaka jest zapisana (lub obecna)
        // Jeúli nie ma zapisu, bierzemy obecny poziom jakoúci
        int currentQualityIndex = PlayerPrefs.GetInt("QualitySetting", QualitySettings.GetQualityLevel());

        graphicsDropdown.value = currentQualityIndex;
        graphicsDropdown.RefreshShownValue(); // Odúwieøamy wyglπd UI

        // Narzucamy jakoúÊ fizycznie (na wypadek gdyby startowa by≥a inna)
        QualitySettings.SetQualityLevel(currentQualityIndex);


        // --- 2. OBS£UGA DèWI KU (To co mia≥eú wczeúniej) ---
        float volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        volumeSlider.value = volume;
        // Bezpieczne ustawienie mixera na start
        float safeVolume = Mathf.Max(volume, 0.0001f);
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(safeVolume) * 20);
    }

    // TÍ funkcjÍ podepniesz pod Dropdown
    public void SetQuality(int qualityIndex)
    {
        // Zmieniamy jakoúÊ w silniku
        QualitySettings.SetQualityLevel(qualityIndex);

        // Zapisujemy wybÛr gracza
        PlayerPrefs.SetInt("QualitySetting", qualityIndex);
    }

    // TÍ funkcjÍ podepniesz pod Slider (tÍ poprawionπ wersjÍ)
    public void SetVolume(float volume)
    {
        float safeVolume = Mathf.Max(volume, 0.0001f);
        float dbVolume = Mathf.Log10(safeVolume) * 20;
        if (dbVolume < -80f) dbVolume = -80f;

        audioMixer.SetFloat("MasterVolume", dbVolume);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }
}