using UnityEngine;
using System.Collections; // Potrzebne do Coroutine
public class CheckPointScript : MonoBehaviour
{
    private Collider col;
    private RespawnScript respawn;
    [SerializeField] private GameObject checkpointTextUI;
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
            if (checkpointTextUI != null)
            {
                StartCoroutine(ShowCheckpointMessage());
            }

            col.enabled = false;
                
        }
    }
    IEnumerator ShowCheckpointMessage()
    {
        checkpointTextUI.SetActive(true); // Poka¿ napis
        yield return new WaitForSeconds(3.0f); // Czekaj 3 sekundy
        checkpointTextUI.SetActive(false); // Ukryj napis
    }
}
