using UnityEngine;

public class PistonRodMove : MonoBehaviour
{
    public Transform ROD;

    public float moveDistance = 5f;

    public float speed = 10f;

    private Vector3 startPos;

    private Vector3 endPos;

    private bool movingForward = true;

    void Start()
    {
        // Save starting position
        startPos = ROD.localPosition;

        // Move in X direction
        endPos = startPos + new Vector3(5f, 0f, 0f);
    }

    void Update()
    {
        MoveRod();
    }

    void MoveRod()
    {
        if (movingForward)
        {
            ROD.localPosition = Vector3.MoveTowards(
                ROD.localPosition,
                endPos,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(
                ROD.localPosition,
                endPos) < 0.01f)
            {
                movingForward = false;
            }
        }
        else
        {
            ROD.localPosition = Vector3.MoveTowards(
                ROD.localPosition,
                startPos,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(
                ROD.localPosition,
                startPos) < 0.01f)
            {
                movingForward = true;
            }
        }
    }
}