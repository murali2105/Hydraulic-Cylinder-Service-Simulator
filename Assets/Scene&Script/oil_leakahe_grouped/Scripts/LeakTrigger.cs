using UnityEngine;

public class LeakTrigger : MonoBehaviour
{
    public GameObject emergencyLight;
    public GameObject oilLeakParticle;
    public GameObject warningText;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Hand"))
        {
            triggered = true;

            emergencyLight.SetActive(true);
            oilLeakParticle.SetActive(true);
            warningText.SetActive(true);

            Debug.Log("Leakage Triggered");
        }
    }
}