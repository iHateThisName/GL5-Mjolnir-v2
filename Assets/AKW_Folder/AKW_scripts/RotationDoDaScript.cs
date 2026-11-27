using UnityEngine;

public class RotationDoDaScript : MonoBehaviour
{
    [Header("RotationSpeed")]
    public float RotationSpeed = 5f;

    [Header("RotationAxis")]
    public bool X = false;
    public bool Y = false;
    public bool Z = false;

    [Header("NegativeRotationAxis")]
    public bool NegativeX = false;
    public bool NegativeY = false;
    public bool NegativeZ = false;


    void Update()
    {
        if (X == true && NegativeX == false)
        {
            transform.Rotate(RotationSpeed * Time.deltaTime, 0, 0);
        }
        else if (X && NegativeX)
        {
            transform.Rotate(-RotationSpeed * Time.deltaTime, 0, 0);
        }

        if (Y == true && NegativeY == false)
        {
            transform.Rotate(0, RotationSpeed * Time.deltaTime, 0);
        }
        else if (Y && NegativeY)
        {
            transform.Rotate(0, -RotationSpeed * Time.deltaTime, 0);
        }
        if (Z == true && NegativeZ == false)
        {
            transform.Rotate(0, 0, RotationSpeed * Time.deltaTime);
        }
        else if (Z && NegativeZ)
        {
            transform.Rotate(0, 0, -RotationSpeed * Time.deltaTime);
        }
    }
}
