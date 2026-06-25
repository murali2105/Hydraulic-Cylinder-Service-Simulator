using UnityEngine;

public class FrontGlandGrabStep : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    private Vector3 startPosition;
    private bool completed = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (completed) return;

        // Meta grab usually moves object instantly
        if (Vector3.Distance(transform.position, startPosition) > 6f)
        {
            completed = true;

            manager.FrontGlandInstalled();

            Debug.Log("Front Gland Grabbed");
        }
    }
}