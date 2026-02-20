using UnityEngine;

public class Equipment : MonoBehaviour
{
    public enum BodyPart
    {
        Head,
        Arm,
        Legs
    }
    public BodyPart equipmentPart;

    public RobotPart robotPart;
}
