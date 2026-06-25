using UnityEngine;

public class StartMachine : MonoBehaviour
{
    public Animator cylinderAnimator;

    public AudioSource machineSound;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something touched button");

        if (other.CompareTag("Hand"))
        {
            Debug.Log("Hand detected");

            cylinderAnimator.enabled = true;

            machineSound.Play();
        }
    }
}