using UnityEngine;

public class BlinkLight : MonoBehaviour
{
    public Light emergencyLight;
    public float blinkSpeed = 0.5f;

    void Start()
    {
        InvokeRepeating("Blink", 0f, blinkSpeed);
    }

    void Blink()
    {
        emergencyLight.enabled = !emergencyLight.enabled;
    }
}