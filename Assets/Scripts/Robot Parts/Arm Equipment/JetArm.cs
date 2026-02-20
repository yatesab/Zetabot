using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class JetArm : ArmEquipment
{
    [Header("Jet Arm Settings")]
    [SerializeField] private float airForce;

    public ForceMode mode;

    private bool triggerIsPulled = false;

    private void FixedUpdate()
    {
        if (triggerIsPulled)
        {
            PlayerBody.AddForce(transform.forward * -1f * airForce, mode);
        }
    }

    void OnDestroy()
    {
        DeactivateInputs();
    }

    public override void ActivateInputs()
    {
        _grabActionReference = AddAction(Arm.grabAction, ActivateJetArm, StopJetArm);
    }

    public override void DeactivateInputs()
    {
        RemoveAction(_grabActionReference, ActivateJetArm, StopJetArm);
    }

    void ActivateJetArm(InputAction.CallbackContext obj)
    {
        triggerIsPulled = true;
    }

    void StopJetArm(InputAction.CallbackContext obj)
    {
        triggerIsPulled = false;
    }
}
