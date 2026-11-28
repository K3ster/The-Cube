using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Upewnij siê, ¿e gracz ma tag "Player"
        {
            Entity player = other.GetComponent<Entity>();
            if (player != null)
            {
                
                player.currentHealth=player.MAXHealth;
                Destroy(gameObject);
                if (player.heartSystem != null)
                {
                    player.heartSystem.UpdateHearts(player.currentHealth); // Aktualizuj serca (Gracz)
                }
            }
            
        }
    }
}
