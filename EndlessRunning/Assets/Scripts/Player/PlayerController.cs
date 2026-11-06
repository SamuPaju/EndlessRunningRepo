using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Different type of actions
/// </summary>
enum ActionType
{
    nothing,
    switchLaneLeft,
    switchLaneRight,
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
    Animator anim;
    public Transform[] runningLanes;
    int currentLane;

    Action action;
    ActionType pendingAction = ActionType.nothing;

    public string[] obstacleTags;
    PlayerHealth playerHealth;
    [SerializeField] GameObject indicator;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        anim = GetComponentInChildren<Animator>();
    }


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
                if (!action.actionActive)
                    StartCoroutine(DoAction(ActionType.switchLaneLeft));
                else///Check that if done twice the value of currentLane is already changed
                {
                    if (pendingAction == ActionType.switchLaneRight)
                        pendingAction = ActionType.nothing;
                    else
                        pendingAction = ActionType.switchLaneLeft;
                }
            }
        }
        // Move to right lane
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            if (currentLane < runningLanes.Length - 1)
            {
                if (!action.actionActive)
                    StartCoroutine(DoAction(ActionType.switchLaneRight));
                else///Check that if done twice the value of currentLane is already changed
                {
                    if (pendingAction == ActionType.switchLaneLeft)
                        pendingAction = ActionType.nothing;
                    else
                        pendingAction = ActionType.switchLaneRight;
                }
            }
        }

        /// Do these with "slight of hand" AKA just animations and triggers
        // Jump
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            if (!action.actionActive)
            {
                StartCoroutine(DoAction(ActionType.Jump));
            }
            else
            {
                if (pendingAction == ActionType.Slide)
                    pendingAction = ActionType.nothing;
                else
                    pendingAction = ActionType.Jump;
            }
        }
        // Slide
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            if (!action.actionActive)
            {
                anim.SetTrigger("Slide");
                StartCoroutine(DoAction(ActionType.Slide));
            }
            else
            {
                if (pendingAction == ActionType.Jump)
                    pendingAction = ActionType.nothing;
                else
                    pendingAction = ActionType.Slide;
            }
        }

        // If there is a pending action once first action is over, activate the pending action
        if (!action.actionActive && pendingAction != ActionType.nothing)
        {
            StartCoroutine(DoAction(pendingAction));
            pendingAction = ActionType.nothing;
        }


        //***For Debug***
        indicator.SetActive(action.actionActive);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Wall
        if (other.CompareTag(obstacleTags[0]))
        {
            playerHealth.EnterCriticalState();
        }
        // Slide Obstacle
        else if (other.CompareTag(obstacleTags[1]))
        {
            if (action.actionActive && action.actionType == ActionType.Slide)
            {
                print("Evade");
            }
            else { playerHealth.EnterCriticalState(); }
        }
        // Jump Obstacle
        else if (other.CompareTag(obstacleTags[2]))
        {
            if (action.actionActive && action.actionType == ActionType.Jump)
            {
                print("Evade");
            }
            else { playerHealth.EnterCriticalState(); }
        }
        // Any evade action Obstacle
        else if (other.CompareTag(obstacleTags[3]))
        {
            if (action.actionActive && action.actionType == ActionType.Jump || action.actionType == ActionType.Slide)
            {
                print("Evade");
            }
            else { playerHealth.EnterCriticalState(); }
        }

        if (other.gameObject.TryGetComponent<Item>(out Item itemScript))
        {
            switch (itemScript.itemType)
            {
                case ItemType.Coin:
                    GameManager.Instance.coins++;
                    break;
                case ItemType.item1:
                    print("Other item picked");
                    break;
            }
            Destroy(other.gameObject);
        }
    }

    /// <summary>
    /// This moves the player to another lane
    /// </summary>
    /// <param name="currentLane">Witch lane number to move (lane number = runningLanes index)</param>
    void SwitchLane(int currentLane)
    {
        // Do animation here
        transform.position = new Vector3(runningLanes[currentLane].position.x, 
            transform.position.y, runningLanes[currentLane].position.z);
    }

    
    IEnumerator DoAction (ActionType actionType)
    {
        action.Set(actionType);

        switch (actionType)
        {
            case ActionType.switchLaneLeft: // With this the wait must be after changing currentLane value
                Debug.LogWarning(action.actionType.ToString());
                currentLane--;
                SwitchLane(currentLane);
                break;
            case ActionType.switchLaneRight: // With this the wait must be after changing currentLane value
                Debug.LogWarning(action.actionType.ToString());
                currentLane++;
                SwitchLane(currentLane);
                break;
            case ActionType.Jump:
                Debug.LogWarning(action.actionType.ToString());
                break;
            case ActionType.Slide:
                Debug.LogWarning(action.actionType.ToString());
                break;
        }

        yield return new WaitForSeconds(0.75f); /// Change time to something not hardcoded

        action.Reset();
    }
}
