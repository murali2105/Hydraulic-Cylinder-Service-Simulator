using UnityEngine;
using System.Collections;

public class FlangeBoltRemove : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    private bool removed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wrench"))
        {
            RemoveBolt();
        }
    }

    public void RemoveBolt()
    {
        if (removed) return;

        removed = true;

        StartCoroutine(UnscrewBolt());
    }

    IEnumerator UnscrewBolt()
    {
        float duration = 1.5f;

        Vector3 startPos = transform.position;
        Vector3 endPos = startPos - transform.forward * 0.1f;

        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;

            transform.position =
                Vector3.Lerp(startPos, endPos, t / duration);

            yield return null;
        }

        yield return new WaitForSeconds(1f);

        gameObject.SetActive(false);

        if (manager != null)
        {
            manager.FlangeBoltRemoved();
        }
    }
}