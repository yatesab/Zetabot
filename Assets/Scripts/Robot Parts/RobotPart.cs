using UnityEngine;

[CreateAssetMenu(fileName = "RobotPart", menuName = "Scriptable Objects/RobotPart")]
public class RobotPart : ScriptableObject
{
    public string Name;

    public GameObject partObject;
}
