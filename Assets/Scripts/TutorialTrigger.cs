using UnityEngine;
using TMPro; // U¿ywamy TextMeshPro (standard w Unity)

public class TutorialTrigger : MonoBehaviour
{
    [Header("Konfiguracja")]
    [TextArea] public string message = "Press Space"; // Treœæ podpowiedzi
    [SerializeField] private GameObject textCanvas;   // Obiekt z napisem (Canvas)
    [SerializeField] private TextMeshProUGUI textComponent; // Sam komponent tekstu do podmiany

    private void Start()
    {
        // Na starcie ukrywamy napis i ustawiamy treœæ
        if (textCanvas != null) textCanvas.SetActive(false);
        if (textComponent != null) textComponent.text = message;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (textCanvas != null) textCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (textCanvas != null) textCanvas.SetActive(false);
        }
    }
}