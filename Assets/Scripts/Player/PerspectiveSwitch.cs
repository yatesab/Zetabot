using UnityEngine;

public class PerspectiveSwitch : MonoBehaviour
{
    public void ToggleRobotPerspective()
    {
        GameStateManager.instance.SwitchScenePerspective();
    }
}
