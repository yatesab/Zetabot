using UnityEngine;
using UnityEngine.InputSystem;

public class PhysicsArm : MonoBehaviour
{
    public InputActionReference triggerAction;
    public InputActionReference grabAction;

    private ConfigurableJoint _joint;
    private ArmEquipment _armEquipment;
    public ArmEquipment ArmEquipment { get { return _armEquipment; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _joint = GetComponent<ConfigurableJoint>();
    }

    public void UpdateEquipment(RobotPart newArmEquipment, Rigidbody playerBody)
    {
        if (_armEquipment != null)
        {
            Destroy(_armEquipment.gameObject);
        }

        if (newArmEquipment != null)
        {
            GameObject newObject = Instantiate(newArmEquipment.partObject, transform);
            newObject.name = newArmEquipment.Name;
            ArmEquipment newEquipment = newObject.GetComponent<ArmEquipment>();
            newEquipment.PlayerBody = playerBody;
            newEquipment.Arm = this;

            _armEquipment = newEquipment;
        }
    }

    public void UpdateJoint(Transform controllerPosition)
    {
        _joint.targetPosition = controllerPosition.localPosition;
        _joint.targetRotation = controllerPosition.localRotation;
    }
}
