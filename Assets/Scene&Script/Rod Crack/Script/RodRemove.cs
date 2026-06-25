using UnityEngine;
using System.Collections;

public class RodRemove : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    private Vector3 startPos;
    private bool removed = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (removed) return;

        float distance =
            Vector3.Distance(transform.position, startPos);

        if (distance > 0.10f)
        {
            removed = true;

            manager.RodRemoved();

            StartCoroutine(HideRod());
        }
    }

    IEnumerator HideRod()
    {
        yield return new WaitForSeconds(3f);

        gameObject.SetActive(false);
    }
}