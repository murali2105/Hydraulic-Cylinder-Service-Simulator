using UnityEngine;

public class SimpleOilCanTrigger : MonoBehaviour
{
    public LowOilLevelSimpleController controller;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FillTrigger"))
        {
            if (controller != null)
            {
                controller.StartFilling();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("FillTrigger"))
        {
            if (controller != null)
            {
                controller.StopFilling();
            }
        }
    }
}