using UnityEngine;

public class RodInstallTrigger : MonoBehaviour
{
    public Transform rod;
    public HydraulicCylinderManager manager;

    bool installed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (installed) return;

        if (other.CompareTag("ReplacementRod"))
        {
            installed = true;

            rod.position = transform.position;
            rod.rotation = transform.rotation;

            manager.NewRodInstalled();

            Debug.Log("ROD INSTALLED");
        }
    }
}