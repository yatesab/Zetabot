using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class AirCannon : ArmEquipment
{
    [Header("Air Cannon Settings")]
    [SerializeField] private float airForce;

    public ForceMode mode;

    void OnDestroy()
    {
        DeactivateInputs();
    }

    public override void ActivateInputs()
    {
        _grabActionReference = AddAction(Arm.grabAction, ActivateAirCannon, null);
    }

    public override void DeactivateInputs()
    {
        RemoveAction(_grabActionReference, ActivateAirCannon, null);
    }

    void ActivateAirCannon(InputAction.CallbackContext obj)
    {
        PlayerBody.AddForce(transform.forward * -1f * airForce , mode);
    }
}
