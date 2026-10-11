using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public Transform[] runningLanes;
    [SerializeField] int currentLane;


    private void Start()
    {
        // Start lane should be middle
        currentLane = 1;
    }


    private void Update()
    {
        // Move to left lane
        if (Keyboard.current.aKey.wasPressedThisFrame)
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
            if (currentLane < runningLanes.Length - 1)
            {
                currentLane++;
                SwitchLane(currentLane);
            }
        }
    }

    /// <summary>
    /// This moves the player to the new lane
    /// </summary>
    /// <param name="currentLane">Witch lane number to move (lane number = runningLanes index)</param>
    void SwitchLane(int currentLane)
    {
        transform.position = new Vector3(runningLanes[currentLane].position.x, 
            transform.position.y, runningLanes[currentLane].position.z);
    }
}
