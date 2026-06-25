using UnityEngine;

public class SimpleWarningTrigger : MonoBehaviour
{
    public LowOilLevelSimpleController controller;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (controller != null)
            {
                controller.ShowWarning();
            }
        }
    }
}