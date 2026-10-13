using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Different type of actions
/// </summary>
enum ActionType
{
    nothing,
    Jump,
    Slide
}

/// <summary>
/// Information on action
/// </summary>
struct Action
{
    public bool actionActive;
    public ActionType actionType;

    public void Set(ActionType actionType)
    {
        actionActive = true;
        this.actionType = actionType;
    }

    public void Reset()
    {
        actionActive = false;
        actionType = ActionType.nothing;
    }
}

public class PlayerController : MonoBehaviour
{

    public Transform[] runningLanes;
    int currentLane;
    bool switchingLanes; // This is for future development
    Action action;


    private void Start()
    {
        // Start lane should be middle
        currentLane = 1;
    }


    private void Update()
    {
        // Move to left lane
        if (Keyboard.current.aKey.wasPressedThisFrame && !action.actionActive)
        {
            if (currentLane > 0)
            {
                currentLane--;
                SwitchLane(currentLane);
            }
        }
        // Move to right lane
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            if (currentLane < runningLanes.Length - 1 && !action.actionActive)
            {
                currentLane++;
                SwitchLane(currentLane);
            }
        }

        /// Do these for real with physics or just with bools and slight of hand
        // Jump
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            if (!switchingLanes)
            {
                action.Set(ActionType.Jump);

                Debug.Log("Jumping");

                action.Reset();
            }
        }
        // Slide
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            if (!switchingLanes)
            {
                action.Set(ActionType.Slide);

                Debug.Log("Sliding");

                action.Reset();
            }
        }
    }

    /// <summary>
    /// This moves the player to the new lane
    /// </summary>
    /// <param name="currentLane">Witch lane number to move (lane number = runningLanes index)</param>
    void SwitchLane(int currentLane)
    {
        switchingLanes = true;

        transform.position = new Vector3(runningLanes[currentLane].position.x, 
            transform.position.y, runningLanes[currentLane].position.z);

        switchingLanes = false;
    }
}
