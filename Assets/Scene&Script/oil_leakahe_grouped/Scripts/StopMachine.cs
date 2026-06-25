using UnityEngine;

public class StopMachine : MonoBehaviour
{
    public Animator cylinderAnimator;

    public GameObject hydraulicSound;

    public GameObject emergencyLight;

    public GameObject warningText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (cylinderAnimator != null)
                cylinderAnimator.enabled = false;

            if (hydraulicSound != null)
                hydraulicSound.SetActive(false);

            if (emergencyLight != null)
                emergencyLight.SetActive(false);

            if (warningText != null)
                warningText.SetActive(false);

            Debug.Log("Machine Stopped");
        }
    }
}