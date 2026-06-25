using UnityEngine;

public class BoltRemove : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wrench"))
        {
            gameObject.SetActive(false);

            Debug.Log(gameObject.name + " Removed");
        }
    }
}