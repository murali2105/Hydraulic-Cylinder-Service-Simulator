using UnityEngine;

public class SealSnapZone : MonoBehaviour
{
    public Transform snapPoint;

    public GameObject oilLeakParticle;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Seal"))
        {
            other.transform.position = snapPoint.position;
            other.transform.rotation = snapPoint.rotation;

            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
            }


            Debug.Log("Seal Snapped!");
        }
    }
}