using UnityEngine;

public class HoseConnect : MonoBehaviour
{
    public Transform connectPoint;
    public HydraulicCylinderManager manager;

    bool connected = false;

    void Update()
    {
        if (connected) return;

        float distance =
            Vector3.Distance(
                transform.position,
                connectPoint.position);

        if (distance < 0.2f)
        {
            connected = true;

            transform.position =
                connectPoint.position;

            transform.rotation =
                connectPoint.rotation;

            manager.HoseConnected();

            Debug.Log("Hose Connected");
        }
    }
}   