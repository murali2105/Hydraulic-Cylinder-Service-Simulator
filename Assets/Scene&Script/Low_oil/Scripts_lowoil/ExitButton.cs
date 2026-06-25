using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitButton : MonoBehaviour
{
    public void ExitScene()
    {
        SceneManager.LoadScene("MainMenu");
    }
}