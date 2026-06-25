using UnityEngine;

public class LeakDetection : MonoBehaviour
{
    public GameObject instructionCanvas;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            instructionCanvas.SetActive(true);
            Debug.Log("Leak Area Detected");
        }
    }
}