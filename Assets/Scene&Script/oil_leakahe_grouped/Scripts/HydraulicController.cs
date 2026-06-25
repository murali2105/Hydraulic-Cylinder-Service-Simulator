using UnityEngine;

public class HydraulicController : MonoBehaviour
{
    [Header("OBJECT NAMES")]
    public Transform ROD;

    public Light WarningLight;

    public AudioSource PumpMotorSound;

    [Header("MOVEMENT SETTINGS")]
    public float moveDistance = 2f;

    public float speed = 2f;

    private Vector3 startPos;

    private Vector3 endPos;

    private bool movingForward = true;

    private bool machineON = false;

    void Start()
    {
        // Save starting position
        startPos = ROD.transform.localPosition;

        // Movement direction
        endPos = startPos + new Vector3(2f, 0f, 0f);

        // Light OFF initially
        WarningLight.intensity = 0f;

        // Stop sound initially
        PumpMotorSound.Stop();
    }

    void Update()
    {
        // Press SPACE to ON/OFF
        if (Input.GetKeyDown(KeyCode.Space))
        {
            machineON = !machineON;

            if (machineON)
            {
                // ON State
                WarningLight.intensity = 5f;

                PumpMotorSound.Play();
            }
            else
            {
                // OFF State
                WarningLight.intensity = 0f;

                PumpMotorSound.Stop();
            }
        }

        // Move hydraulic rod
        if (machineON)
        {
            MoveRod();
        }
    }

    void MoveRod()
    {
        // Forward movement
        if (movingForward)
        {
            ROD.transform.localPosition = Vector3.MoveTowards(
                ROD.transform.localPosition,
                endPos,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(
                ROD.transform.localPosition,
                endPos) < 0.01f)
            {
                movingForward = false;
            }
        }
        // Backward movement
        else
        {
            ROD.transform.localPosition = Vector3.MoveTowards(
                ROD.transform.localPosition,
                startPos,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(
                ROD.transform.localPosition,
                startPos) < 0.01f)
            {
                movingForward = true;
            }
        }
    }
}