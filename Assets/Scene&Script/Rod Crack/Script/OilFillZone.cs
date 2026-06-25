using UnityEngine;

public class OilFillZone : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("OilCan"))
            return;

        Debug.Log("OIL ENTERED");

        manager.progressText.text = "Oil Filling : 100%";

        manager.OilFilled();
    }
}