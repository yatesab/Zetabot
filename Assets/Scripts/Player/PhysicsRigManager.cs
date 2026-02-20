using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;
using static UnityEngine.Rendering.DebugUI;

public enum HandOrientation
{
    Left,
    Right
}

public class PhysicsRigManager : MonoBehaviour
{
    public Transform playerHead;
    public Transform leftController;
    public Transform rightController;

    public ConfigurableJoint headJoint;

    public CapsuleCollider bodyCollider;
    public Rigidbody playerBody;

    public float bodyHeightMin = 0.5f;
    public float bodyHeightMax = 2;

    [SerializeField] private Camera _robotCamera;
    [SerializeField] private PhysicsArm leftArm;
    [SerializeField] private PhysicsArm rightArm;

    private bool _robotActive = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void FixedUpdate()
    {
        if (_robotActive)
        {
            bodyCollider.height = Mathf.Clamp(playerHead.localPosition.y, bodyHeightMin, bodyHeightMax);
            bodyCollider.center = new Vector3(playerHead.localPosition.x, bodyCollider.height / 2, playerHead.localPosition.z);

            leftArm.UpdateJoint(leftController);
            rightArm.UpdateJoint(rightController);

            headJoint.targetPosition = playerHead.localPosition;
        }
    }

    public void ChangePosition(Vector3 newPosition)
    {
        transform.position = newPosition;
        playerBody.transform.position = Vector3.zero;
    }

    public void EnableRobotRig()
    {
        transform.position = GameStateManager.instance.robotSpawn.position;
        playerBody.linearVelocity = Vector3.zero;
        playerBody.position = Vector3.zero;

        if (leftArm.ArmEquipment != null)
        {
            leftArm.ArmEquipment.ActivateInputs();
        }

        if (rightArm.ArmEquipment != null)
        {
            rightArm.ArmEquipment.ActivateInputs();
        }

        _robotActive = true;
    }

    public void DisableRobotRig()
    {
        if (leftArm.ArmEquipment != null)
        {
            leftArm.ArmEquipment.DeactivateInputs();
        }

        if (rightArm.ArmEquipment != null)
        {
            rightArm.ArmEquipment.DeactivateInputs();
        }

        // Put rig in hideLocation
        playerBody.linearVelocity = Vector3.zero;
        playerBody.position = Vector3.zero;

        transform.position = GameStateManager.instance.playerSpawn.position;

        _robotActive = false;
    }

    public void SetupArmEquipment(RobotPart newArmEquipment, HandOrientation handToAssign)
    {
        if (handToAssign == HandOrientation.Left)
        {
            leftArm.UpdateEquipment(newArmEquipment, playerBody);
        } else
        {
            rightArm.UpdateEquipment(newArmEquipment, playerBody);
        }
    }
}
