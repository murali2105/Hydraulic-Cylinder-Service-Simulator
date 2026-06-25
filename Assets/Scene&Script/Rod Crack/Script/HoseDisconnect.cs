using UnityEngine;
using System.Collections;

public class HoseDisconnect : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    private Vector3 startPos;
    private bool done = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (done) return;

        float distance = Vector3.Distance(
            transform.position,
            startPos);

        if (distance > 0.3f)
        {
            done = true;

            manager.HoseDisconnected();

            StartCoroutine(HideHose());

            Debug.Log("Hose Disconnected");
        }
    }

    IEnumerator HideHose()
    {
        yield return new WaitForSeconds(3f);

        gameObject.SetActive(false);
    }
}