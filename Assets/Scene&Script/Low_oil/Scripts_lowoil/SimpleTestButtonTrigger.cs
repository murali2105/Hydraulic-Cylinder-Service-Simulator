using UnityEngine;

public class SimpleTestButtonTrigger : MonoBehaviour
{
    public LowOilLevelSimpleController controller;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TestButton"))
        {
            if (controller != null)
            {
                controller.CompleteTask();
            }
        }
    }
}