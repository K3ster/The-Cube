using UnityEngine;

public class RespawnScript : MonoBehaviour
{
    public Entity player;
    public GameObject respawnPoint;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            player.transform.position = respawnPoint.transform.position;
            player.TakeDamage(null);
            if (player.currentHealth <= 0)
            {
                Debug.Log("Game Over");
                UnityEngine.SceneManagement.SceneManager.LoadScene("Game Over");
            }
        }
    }

}
