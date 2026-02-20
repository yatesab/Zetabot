using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class RobotStand : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor headSocket;
    [SerializeField] private XRSocketInteractor leftArmSocket;
    [SerializeField] private XRSocketInteractor rightArmSocket;
    [SerializeField] private XRSocketInteractor legSocket;

    public void Start()
    {
        headSocket.selectEntered.AddListener(SetHeadEquipment);
        leftArmSocket.selectEntered.AddListener(SetArmEquipment);
        leftArmSocket.selectExited.AddListener(DisableArmEquipment);
        rightArmSocket.selectEntered.AddListener(SetArmEquipment);
        rightArmSocket.selectExited.AddListener(DisableArmEquipment);
        legSocket.selectEntered.AddListener(SetLegEquipment);
    }

    private void SetHeadEquipment(SelectEnterEventArgs arg0)
    {

    }

    private void SetArmEquipment(SelectEnterEventArgs arg0)
    {
        IXRSelectInteractor socket = arg0.interactorObject;
        IXRSelectInteractable equipment = arg0.interactableObject;

        switch (socket.transform.name)
        {
            case "Left Arm Socket":
                GameStateManager.instance.leftArmEquipment = equipment.transform.GetComponent<Equipment>();
                break;
            case "Right Arm Socket":
                GameStateManager.instance.rightArmEquipment = equipment.transform.GetComponent<Equipment>();
                break;
        }
    }

    private void DisableArmEquipment(SelectExitEventArgs args)
    {
        IXRSelectInteractor socket = args.interactorObject;
        IXRSelectInteractable equipment = args.interactableObject;

        switch (socket.transform.name)
        {
            case "Left Arm Socket":
                GameStateManager.instance.leftArmEquipment = null;
                break;
            case "Right Arm Socket":
                GameStateManager.instance.rightArmEquipment = null;
                break;
        }
    }

    private void SetLegEquipment(SelectEnterEventArgs arg0)
    {

    }
}
