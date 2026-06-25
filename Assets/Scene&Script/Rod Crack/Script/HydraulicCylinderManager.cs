using UnityEngine;
using TMPro;

public class HydraulicCylinderManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI progressText;

    [Header("Effects")]
    public GameObject oilEffect;

    [Header("Flange Bolt Removal")]
    public int totalBolts = 4;
    private int removedBolts = 0;

    [Header("Flange Bolt Installation")]
    public int totalInstallBolts = 4;
    private int installedBolts = 0;

    void Start()
    {
        instructionText.text = "Step 1 : Turn OFF Machine";
        progressText.text = "Waiting For Operator";

        if (oilEffect != null)
            oilEffect.SetActive(false);
    }

    // STEP 1
    public void TurnOffMachine()
    {
        instructionText.text = "Step 2 : Disconnect Hose";
        progressText.text = "Machine Power OFF";
    }

    // STEP 2
    public void HoseDisconnected()
    {
        instructionText.text = "Step 3 : Remove Drain Bolt";
        progressText.text = "Hose Disconnected";
    }

    // STEP 3
    public void DrainBoltRemoved()
    {
        instructionText.text = "Step 4 : Drain Oil";
        progressText.text = "Drain Bolt Removed";

        Invoke(nameof(StartOilDrain), 1f);
    }

    // STEP 4
    public void StartOilDrain()
    {
        if (oilEffect != null)
            oilEffect.SetActive(true);

        progressText.text = "Oil Draining...";

        Invoke(nameof(StopOilDrain), 5f);
    }

    void StopOilDrain()
    {
        if (oilEffect != null)
            oilEffect.SetActive(false);

        instructionText.text = "Step 5 : Remove Flange Bolts";
        progressText.text = "Oil Completely Drained";
    }

    // STEP 5
    public void FlangeBoltRemoved()
    {
        removedBolts++;

        progressText.text =
            removedBolts + " / " +
            totalBolts + " Bolts Removed";

        if (removedBolts >= totalBolts)
        {
            instructionText.text = "Step 6 : Remove Front Gland";
            progressText.text = "All Flange Bolts Removed";
        }
    }

    // STEP 6
    public void FrontGlandRemoved()
    {
        instructionText.text = "Step 7 : Pull Out Rod";
        progressText.text = "Front Gland Removed";
    }

    // STEP 7
    public void RodRemoved()
    {
        instructionText.text = "Step 8 : Install New Rod";
        progressText.text = "Rod Removed";
    }

    // STEP 8
    public void NewRodInstalled()
    {
        instructionText.text = "Step 9 : Install Front Gland";
        progressText.text = "New Rod Installed";
    }

    // STEP 9
    public void FrontGlandInstalled()
    {
        instructionText.text = "Step 10 : Install Flange Bolts";
        progressText.text = "Front Gland Installed";

        installedBolts = 0;
    }

    // STEP 10
    public void BoltInstalled()
    {
        installedBolts++;

        progressText.text =
            installedBolts + " / " +
            totalInstallBolts +
            " Bolts Installed";

        if (installedBolts >= totalInstallBolts)
        {
            instructionText.text = "Step 11 : Install Drain Bolt";
            progressText.text = "All Flange Bolts Installed";
        }
    }

    // STEP 11
    public void DrainBoltInstalled()
    {
        instructionText.text = "Step 12 : Fill Hydraulic Oil";
        progressText.text = "Drain Bolt Installed";
    }

    // STEP 12
    public void OilFilled()
    {
        instructionText.text = "Step 13 : Connect Hose";
        progressText.text = "Hydraulic Oil Filled";
    }

    // STEP 13
    public void HoseConnected()
    {
        instructionText.text = "Step 14 : Start Machine";
        progressText.text = "Hose Connected";
    }

    // STEP 14
    public void MachineStarted()
    {
        instructionText.text = "JOB COMPLETED";
        progressText.text = "Hydraulic Cylinder Repaired Successfully";
    }
}