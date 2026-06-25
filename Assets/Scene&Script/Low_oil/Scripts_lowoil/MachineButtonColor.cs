using UnityEngine;

public class MachineButtonColor : MonoBehaviour
{
    public Renderer buttonRenderer;

    public Material redMaterial;
    public Material greenMaterial;

    public bool machineOn = false;

    void Start()
    {
        UpdateColor();
    }

    public void SetMachineState(bool state)
    {
        machineOn = state;
        UpdateColor();
    }

    void UpdateColor()
    {
        if (buttonRenderer == null) return;

        if (machineOn)
        {
            buttonRenderer.material = greenMaterial;
        }
        else
        {
            buttonRenderer.material = redMaterial;
        }
    }
}