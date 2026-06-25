using UnityEngine;

public class DrainBoltInstall : MonoBehaviour
{
    public Transform drainHolePoint;
    public HydraulicCylinderManager manager;

    private bool installed = false;

    void Update()
    {
        if (installed) return;

        float distance =
            Vector3.Distance(
                transform.position,
                drainHolePoint.position);

        if (distance < 0.15f)
        {
            installed = true;

            transform.position =
                drainHolePoint.position;

            transform.rotation =
                drainHolePoint.rotation;

            manager.DrainBoltInstalled();

            Debug.Log("Drain Bolt Installed");
        }
    }
}