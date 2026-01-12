using Unity.AppUI.UI;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Button_StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SaveScene");
    }
    public void Button_MenuGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }
    public void Button_EndGame()
    {
        Application.Quit();
        Debug.Log("Game has been exited.");
    }
}
