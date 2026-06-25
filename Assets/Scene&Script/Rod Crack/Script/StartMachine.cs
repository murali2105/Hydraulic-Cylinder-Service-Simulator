using UnityEngine;

public class MachineStartTrigger : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    bool started = false;

    private void OnTriggerEnter(Collider other)
    {
        if (started) return;

        started = true;

        manager.MachineStarted();

        Debug.Log("MACHINE STARTED");
    }
}