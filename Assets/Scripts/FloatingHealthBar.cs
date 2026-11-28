using UnityEngine;
using UnityEngine.UI;

public class FloatingHealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage; // Obrazek, który bêdzie siê zmniejsza³ (zielony/czerwony)

    // Metoda do aktualizacji paska (0.0 do 1.0)
    public void UpdateHealthBar(float currentValue, float maxValue)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = currentValue / maxValue;
        }
    }


}