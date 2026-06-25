using UnityEngine;

public class RodSnapZone : MonoBehaviour
{
    public Transform rodTargetPoint;

    public GameObject oilLeakParticle;

    public Transform pistonRod;

    private bool rodRemoved = false;

    private void Update()
    {
        if (Vector3.Distance(pistonRod.position, rodTargetPoint.position) > 0.5f)
        {
            rodRemoved = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PistonRod") && rodRemoved)
        {
            other.transform.position = rodTargetPoint.position;
            other.transform.rotation = rodTargetPoint.rotation;

            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
            }

            oilLeakParticle.SetActive(false);

            Debug.Log("Rod Refixed!");
        }
    }
}