using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public float Health, MaxHealth,Width,Height;
    [SerializeField]
    private RectTransform healthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetMaxHealth(float MaxHealth)
    {

    }
    public void SetHealth(float health)
    {
        Health= health;
        float newWidth = (Health / MaxHealth) * Width;
        healthBar.sizeDelta = new Vector2(newWidth, Height);
    }
}
