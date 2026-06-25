using UnityEngine;

public class OilCanTriggerHide : MonoBehaviour
{
    public GameObject oilCanGuideCanvas;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("OilCan"))
        {
            oilCanGuideCanvas.SetActive(false);
        }
    }
}