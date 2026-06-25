using UnityEngine;
using TMPro;
using System.Collections;

public class OilFillSimple : MonoBehaviour
{
    public HydraulicCylinderManager manager;

    bool started = false;

    public void StartFilling()
    {
        if (started) return;

        started = true;

        StartCoroutine(FillRoutine());
    }

    IEnumerator FillRoutine()
    {
        for (int i = 0; i <= 100; i++)
        {
            manager.progressText.text =
                "Oil Filling : " + i + "%";

            yield return new WaitForSeconds(0.03f);
        }

        manager.OilFilled();
    }
}