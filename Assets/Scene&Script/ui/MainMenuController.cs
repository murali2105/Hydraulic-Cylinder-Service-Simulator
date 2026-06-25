using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject startPagePanel;
    public GameObject optionsPagePanel;

    [Header("Brightness")]
    public CanvasGroup brightnessOverlay;

    [Header("Scene Names")]
    public string takeTourScene;
    public string oilLeakageScene;
    public string lowLevelOilScene;
    public string rodFaultScene;

    // ---------------- MENU NAVIGATION ----------------

    public void OpenStartPage()
    {
        mainMenuPanel.SetActive(false);
        startPagePanel.SetActive(true);
        optionsPagePanel.SetActive(false);
    }

    public void OpenOptionsPage()
    {
        mainMenuPanel.SetActive(false);
        startPagePanel.SetActive(false);
        optionsPagePanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        mainMenuPanel.SetActive(true);
        startPagePanel.SetActive(false);
        optionsPagePanel.SetActive(false);
    }

    // ---------------- SETTINGS ----------------

    public void SetBrightness(float value)
    {
        if (brightnessOverlay != null)
        {
            brightnessOverlay.alpha = 1f - value;
        }
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
    }

    // ---------------- SCENE LOADING ----------------

    public void LoadTakeTourScene()
    {
        SceneManager.LoadScene(takeTourScene);
    }

    public void LoadOilLeakageScene()
    {
        SceneManager.LoadScene(oilLeakageScene);
    }

    public void LoadLowLevelOilScene()
    {
        SceneManager.LoadScene(lowLevelOilScene);
    }

    public void LoadRodFaultScene()
    {
        SceneManager.LoadScene(rodFaultScene);
    }

    // ---------------- EXIT ----------------

    public void ExitGame()
    {
        Debug.Log("Exit clicked");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}