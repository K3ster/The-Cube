using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HealthHeartSystem : MonoBehaviour
{
    [Header("Konfiguracja")]
    [SerializeField] private GameObject heartPrefab; // Twój HeartTemplate
    [SerializeField] private Transform heartContainer; // Twój HealthContainer

    [Header("Grafiki")]
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart; // Opcjonalne, jeœli chcesz pokazywaæ puste sloty

    private List<Image> hearts = new List<Image>();

    // Tê metodê wywo³a Entity w Awake (zamiast SetMaxHealth)
    public void InitializeHearts(int maxHealth)
    {
        // 1. Wyczyœæ stare serca (jeœli s¹)
        foreach (Transform child in heartContainer)
        {
            if (child.gameObject != heartPrefab) // Nie usuwaj szablonu!
                Destroy(child.gameObject);
        }
        hearts.Clear();

        // 2. Stwórz nowe serca
        for (int i = 0; i < maxHealth; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, heartContainer);
            newHeart.SetActive(true); // W³¹czamy, bo szablon jest wy³¹czony

            Image heartImage = newHeart.GetComponent<Image>();
            heartImage.sprite = fullHeart;

            hearts.Add(heartImage);
        }
    }

    // Tê metodê wywo³a Entity w Update/TakeDamage (zamiast SetHealth)
    public void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            if (i < currentHealth)
            {
                // Serce pe³ne
                hearts[i].sprite = fullHeart;
                hearts[i].enabled = true; // W³¹czamy grafikê
            }
            else
            {
                // Serce puste
                if (emptyHeart != null)
                {
                    hearts[i].sprite = emptyHeart;
                }
                else
                {
                    hearts[i].enabled = false; // Po prostu zniknij serce, jeœli nie mamy grafiki "pustego"
                }
            }
        }
    }
}