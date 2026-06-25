using UnityEngine;

public class NewRodInstall : MonoBehaviour
{
    public Transform insertPoint;
    public HydraulicCylinderManager manager;

    private bool installed = false;

    void Update()
    {
        if (installed) return;

        if (insertPoint == null) return;

        float distance =
            Vector3.Distance(
                transform.position,
                insertPoint.position);

        Debug.Log("Rod Distance = " + distance);

        // Increase detection range for VR
        if (distance < 0.5f)
        {
            installed = true;

            transform.position =
                insertPoint.position;

            transform.rotation =
                insertPoint.rotation;

            Debug.Log("NEW ROD INSTALLED");

            if (manager != null)
            {
                manager.NewRodInstalled();
            }
        }
    }
}