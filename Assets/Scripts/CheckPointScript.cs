using UnityEngine;

public class CheckPointScript : MonoBehaviour
{
    private Collider col;
    private RespawnScript respawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col = GetComponent<Collider>();
        respawn = GameObject.FindGameObjectWithTag("Respawn").GetComponent<RespawnScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

                respawn.respawnPoint = this.gameObject;
                col.enabled = false;
                
        }
    }
}
