using UnityEngine;
using UnityEngine.SceneManagement;

public class VRRayExitButton : MonoBehaviour
{
    public string mainMenuSceneName = "Main Menu";

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Debug.Log("Exit cube clicked. Loading Main Menu...");
        SceneManager.LoadScene(mainMenuSceneName);
    }
}