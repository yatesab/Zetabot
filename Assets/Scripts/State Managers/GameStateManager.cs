using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager instance { get; private set; }

    [SerializeField] private Transform WorldWrapper;
    public Vector3 hidelocation;

    public RobotStand robotStand;
    public Transform robotSpawn;
    public Transform playerSpawn;

    private bool _inRobotView = false;

    private Equipment _leftArmEquipment;
    public Equipment leftArmEquipment { 
        get
        {
            return _leftArmEquipment;
        }
        set
        {
            physicsRigManager.SetupArmEquipment(value?.robotPart, HandOrientation.Left);
            _leftArmEquipment = value;
        }
    }

    private Equipment _rightArmEquipment;
    public Equipment rightArmEquipment
    {
        get
        {
            return _rightArmEquipment;
        }
        set
        {
            physicsRigManager.SetupArmEquipment(value?.robotPart, HandOrientation.Right);

            _rightArmEquipment = value;
        }
    }

    [SerializeField] private PhysicsRigManager physicsRigManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one Player Condition Manager");
        }
        instance = this;
    }

    public void SwitchScenePerspective()
    {
        if (_inRobotView)
        {
            WorldWrapper.localScale = new Vector3(1, 1, 1);

            //robotStand.gameObject.SetActive(true);

            physicsRigManager.DisableRobotRig();

            _inRobotView = false;
        } else
        {
            WorldWrapper.localScale = new Vector3(5, 5, 5);

            //robotStand.gameObject.SetActive(false);

            physicsRigManager.EnableRobotRig();

            _inRobotView = true;
        }
    }
}
