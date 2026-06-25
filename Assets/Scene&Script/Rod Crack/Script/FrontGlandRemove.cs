using UnityEngine;
using System.Collections;

public class FrontGlandRemove : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    private bool removed = false;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (removed) return;

        // Check only forward movement
        float forwardDistance =
            Vector3.Dot(transform.position - startPos,
                        transform.forward);

        if (forwardDistance > 0.10f)    
        {
            removed = true;

            manager.FrontGlandRemoved();

            StartCoroutine(HideGland());
        }
    }

    IEnumerator HideGland()
    {
        yield return new WaitForSeconds(2f);

        gameObject.SetActive(false);
    }
}