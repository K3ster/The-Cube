using UnityEngine;

public class Portal : MonoBehaviour
{
    public int currentLevelID = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Upewnij siê, ¿e gracz ma tag "Player"
        {
            float finalTime = Time.timeSinceLevelLoad;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() == UnityEngine.SceneManagement.SceneManager.GetSceneByName("Level1"))
            { UnityEngine.SceneManagement.SceneManager.LoadScene("Level2"); currentLevelID = 1; }
            else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() == UnityEngine.SceneManagement.SceneManager.GetSceneByName("Level2"))
            { UnityEngine.SceneManagement.SceneManager.LoadScene("Level3"); currentLevelID = 2; }
            else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() == UnityEngine.SceneManagement.SceneManager.GetSceneByName("Level3"))
            { UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); currentLevelID = 3; }


            if (GameManager.instance != null)
            {
                GameManager.instance.CompleteLevel(currentLevelID, finalTime);
            }
        }
    }
}
