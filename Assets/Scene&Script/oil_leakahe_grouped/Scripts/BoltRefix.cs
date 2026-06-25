using UnityEngine;

public class BoltRefix : MonoBehaviour
{
    public GameObject boltObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wrench"))
        {
            boltObject.SetActive(true);

            Debug.Log("Bolt Refixed!");
        }
    }
}