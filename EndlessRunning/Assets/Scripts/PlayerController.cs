using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public Transform[] runningLanes;
    int currentLane;
    bool switchingLanes; // This is for future development
    bool actionActive; /// Change this to own custom data type that has a bool for this and some way of noting what action is happening 
        /// This is better than handling multiple bools


    private void Start()
    {
        // Start lane should be middle
        currentLane = 1;
    }


    private void Update()
    {
        // Move to left lane
        if (Keyboard.current.aKey.wasPressedThisFrame && !actionActive)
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
            if (currentLane < runningLanes.Length - 1 && !actionActive)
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
                actionActive = true;

                Debug.Log("Jumping");

                actionActive = false;
            }
        }
        // Slide
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            if (!switchingLanes)
            {
                actionActive = true;

                Debug.Log("Sliding");

                actionActive = false;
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
