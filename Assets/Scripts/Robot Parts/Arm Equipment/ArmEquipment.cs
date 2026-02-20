using System;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class ArmEquipment : MonoBehaviour
{
    public PhysicsArm Arm { get; set; }
    public Rigidbody PlayerBody { get; set; }

    protected InputActionReference _triggerActionReference;
    protected InputActionReference _grabActionReference;

    public abstract void ActivateInputs();
    public abstract void DeactivateInputs();

    public InputActionReference AddAction(InputActionReference newInput, Action<InputAction.CallbackContext> activateAction, Action<InputAction.CallbackContext>? cancelAction)
    {
        newInput.action.performed += activateAction;
        if (cancelAction != null)
        {
            newInput.action.canceled += cancelAction;
        }

        return newInput;
    }

    public void RemoveAction(InputActionReference oldInput, Action<InputAction.CallbackContext> activateAction, Action<InputAction.CallbackContext>? cancelAction)
    {
        oldInput.action.performed -= activateAction;
        if (cancelAction != null)
        {
            oldInput.action.canceled -= cancelAction;
        }
    }
}
