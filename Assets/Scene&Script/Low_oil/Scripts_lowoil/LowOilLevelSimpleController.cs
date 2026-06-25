using UnityEngine;
using TMPro;

public class LowOilLevelSimpleController : MonoBehaviour
{
    [Header("Oil Level")]
    public Transform oilLevelVisual;
    public float currentOilLevel = 0.1f;
    public float correctOilLevel = 0.6f;
    public float fillSpeed = 0.2f;

    [Header("Oil Color")]
    public Renderer oilRenderer;
    public Color lowOilColor = Color.red;
    public Color correctOilColor = Color.green;

    [Header("Effects")]
    public ParticleSystem pouringOilEffect;

    [Header("Audio")]
    public AudioSource abnormalSound;
    public AudioSource normalSound;

    [Header("Piston Animation")]
    public Animator pistonAnimator;

    [Header("UI")]
    public TMP_Text instructionText;

    [Header("Test Button Visual")]
    public MachineButtonColor testButtonColor;

    [Header("Status")]
    public bool machineStopped = false;
    public bool isFilling = false;
    public bool oilLevelCorrect = false;
    public bool taskCompleted = false;

    void Start()
    {
        SetOilLevel(currentOilLevel);

        if (pouringOilEffect != null)
            pouringOilEffect.Stop();

        if (normalSound != null)
            normalSound.Stop();

        if (abnormalSound != null && !abnormalSound.isPlaying)
            abnormalSound.Play();

        if (pistonAnimator != null)
            pistonAnimator.speed = 1f;

        if (oilRenderer != null)
            oilRenderer.material.color = lowOilColor;

        if (testButtonColor != null)
            testButtonColor.SetMachineState(true);

        if (instructionText != null)
            instructionText.text = "Move near the hydraulic cylinder and inspect the machine.";
    }

    void Update()
    {
        if (isFilling && machineStopped && !oilLevelCorrect)
        {
            currentOilLevel += fillSpeed * Time.deltaTime;

            if (currentOilLevel > correctOilLevel)
                currentOilLevel = correctOilLevel;

            SetOilLevel(currentOilLevel);

            if (currentOilLevel >= correctOilLevel)
            {
                oilLevelCorrect = true;
                isFilling = false;

                if (oilRenderer != null)
                    oilRenderer.material.color = correctOilColor;

                if (pouringOilEffect != null)
                    pouringOilEffect.Stop();

                if (testButtonColor != null)
                    testButtonColor.SetMachineState(false);

                if (instructionText != null)
                    instructionText.text = "Oil level is correct. Press the Test Button to start the machine.";
            }
        }
    }

    void SetOilLevel(float level)
    {
        if (oilLevelVisual == null)
            return;

        Vector3 scale = oilLevelVisual.localScale;
        scale.y = level;
        oilLevelVisual.localScale = scale;
    }

    public void ShowWarning()
    {
        if (instructionText != null)
            instructionText.text = "Warning: Low Oil Level Fault Detected. Press the Test Button to stop the machine.";
    }

    public void StartFilling()
    {
        if (!machineStopped)
        {
            if (instructionText != null)
                instructionText.text = "Stop the machine first using the Test Button.";

            return;
        }

        if (oilLevelCorrect)
            return;

        isFilling = true;

        if (pouringOilEffect != null)
            pouringOilEffect.Play();

        if (instructionText != null)
            instructionText.text = "Adding hydraulic oil...";
    }

    public void StopFilling()
    {
        isFilling = false;

        if (pouringOilEffect != null)
            pouringOilEffect.Stop();
    }

    public void CompleteTask()
    {
        if (taskCompleted)
            return;

        // First Test Button Press
        if (!machineStopped)
        {
            machineStopped = true;

            if (pistonAnimator != null)
                pistonAnimator.speed = 0f;

            if (abnormalSound != null)
                abnormalSound.Stop();

            if (testButtonColor != null)
                testButtonColor.SetMachineState(false);

            if (instructionText != null)
                instructionText.text = "Machine stopped successfully. Refill the hydraulic oil tank.";

            return;
        }

        if (!oilLevelCorrect)
        {
            if (instructionText != null)
                instructionText.text = "Oil level is still low. Continue refilling the hydraulic oil tank.";

            return;
        }

        // Second Test Button Press
        taskCompleted = true;

        if (pistonAnimator != null)
            pistonAnimator.speed = 1f;

        if (normalSound != null)
            normalSound.Play();

        if (testButtonColor != null)
            testButtonColor.SetMachineState(true);

        if (instructionText != null)
            instructionText.text = "Machine started successfully. Task Completed Successfully. Press the Exit Button.";
    }
}