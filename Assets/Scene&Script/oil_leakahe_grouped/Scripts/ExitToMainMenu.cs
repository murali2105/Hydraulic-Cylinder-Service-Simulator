using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToMainMenu : MonoBehaviour
{
    public string mainMenuSceneName = "Main Menu";

    public void GoToMainMenu()
    {
        Debug.Log("Exit button clicked. Going to Main Menu...");
        SceneManager.LoadScene(mainMenuSceneName);
    }
}                      