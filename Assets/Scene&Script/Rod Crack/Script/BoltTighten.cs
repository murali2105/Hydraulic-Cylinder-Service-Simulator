using UnityEngine;
using System.Collections;

public class BoltTighten : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    bool tightened = false;

    private void OnTriggerEnter(Collider other)
    {
        if (tightened) return;

        if (other.CompareTag("Wrench"))
        {
            tightened = true;
            StartCoroutine(TightenBolt());
        }
    }

    IEnumerator TightenBolt()
    {
        Vector3 startPos = transform.localPosition;

        // Move inside 3 cm
        Vector3 endPos = startPos + transform.forward * 0.03f;

        float timer = 0f;

        while (timer < 2f)
        {
            timer += Time.deltaTime;

            transform.Rotate(0, 0, -720 * Time.deltaTime);

            transform.localPosition =
                Vector3.Lerp(startPos, endPos, timer / 2f);

            yield return null;
        }

        // Final exact position
        transform.localPosition = endPos;

        // Lock bolt permanently
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        manager.BoltInstalled();

        Debug.Log("Bolt Tightened");
    }
}