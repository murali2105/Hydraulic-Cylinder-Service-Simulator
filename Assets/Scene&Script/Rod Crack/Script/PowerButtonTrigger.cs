using UnityEngine;

public class PowerButtonTrigger : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    private bool pressed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (pressed) return;

        pressed = true;

        manager.TurnOffMachine();

        Debug.Log("Machine OFF");
    }
}