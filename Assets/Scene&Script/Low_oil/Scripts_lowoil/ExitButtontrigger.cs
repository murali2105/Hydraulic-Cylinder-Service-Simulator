using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitButtonTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RightHand"))
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}