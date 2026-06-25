using UnityEngine;
using UnityEngine.SceneManagement;

public class TouchExitToMainMenu : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";
    private bool isLoading = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Exit touched by: " + other.name);

        if (isLoading) return;

        if (other.name.Contains("PlayerController") || other.CompareTag("VRController"))
        {
            isLoading = true;
            Debug.Log("Loading Main Menu...");
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}