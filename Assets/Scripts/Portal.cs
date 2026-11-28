using System.Collections;
using UnityEngine;
using PixeLadder.EasyTransition;
public class Portal : MonoBehaviour
{
    [SerializeField] private GameObject checkpointTextUI;
    [SerializeField] private TransitionEffect effect;


    public int currentLevelID = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Upewnij siê, ¿e gracz ma tag "Player"
        {
            float finalTime = Time.timeSinceLevelLoad;
            if (checkpointTextUI != null)
            {
                StartCoroutine(ShowCheckpointMessage());
            }

            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() == UnityEngine.SceneManagement.SceneManager.GetSceneByName("Level1"))
            { SceneTransitioner.Instance.LoadScene("Level2", effect); currentLevelID = 1; }
            else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() == UnityEngine.SceneManagement.SceneManager.GetSceneByName("Level2"))
            { SceneTransitioner.Instance.LoadScene("Level3", effect); currentLevelID = 2; }
            else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() == UnityEngine.SceneManagement.SceneManager.GetSceneByName("Level3"))
            { SceneTransitioner.Instance.LoadScene("You Win", effect); currentLevelID = 3; }


            if (GameManager.instance != null)
            {
                GameManager.instance.CompleteLevel(currentLevelID, finalTime);
            }
        }
    }

    IEnumerator ShowCheckpointMessage()
    {
        checkpointTextUI.SetActive(true); // Poka¿ napis
        yield return new WaitForSeconds(3.0f); // Czekaj 3 sekundy
        checkpointTextUI.SetActive(false); // Ukryj napis
    }
}
