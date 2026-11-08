using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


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

    /// <summary>
    /// Set given action active
    /// </summary>
    /// <param name="actionType"></param>
    public void Set(ActionType actionType)
    {
        actionActive = true;
        this.actionType = actionType;
    }

    /// <summary>
    /// Reset action
    /// </summary>
    public void Reset()
    {
        actionActive = false;
        actionType = ActionType.nothing;
    }
}

/// <summary>
/// Handle Player movements and actions
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    public Transform[] runningLanes;
    int currentLane;

    Action action;
    ActionType pendingAction = ActionType.nothing;

    public string[] obstacleTags;
    PlayerHealth playerHealth;

    [Header("Jump")]
    public float jumpHeight = 3f;
    [SerializeField] float jumpDuration = 0.8f;

    [Header("Action timers")]
    [SerializeField] float slideTime = 1.1f;
    [SerializeField] float jumpTime = 1f;
    [SerializeField] float switchLaneTime = 0.75f;

    [SerializeField, Space(30)] GameObject indicator;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }


    private void Start()
    {
        // Start lane should be middle
        currentLane = 1;
    }


    private void Update()
    {
        Movement();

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
            { print("Evade"); }
            else { playerHealth.EnterCriticalState(); }
        }
        // Jump Obstacle
        else if (other.CompareTag(obstacleTags[2]))
        {
            if (action.actionActive && action.actionType == ActionType.Jump)
            { print("Evade"); }
            else { playerHealth.EnterCriticalState(); }
        }
        // Any evade action Obstacle
        else if (other.CompareTag(obstacleTags[3]))
        {
            if (action.actionActive && action.actionType == ActionType.Jump || action.actionType == ActionType.Slide)
            { print("Evade"); }
            else { playerHealth.EnterCriticalState(); }
        }

        if (other.gameObject.TryGetComponent<Item>(out Item itemScript))
        {
            switch (itemScript.itemType)
            {
                case ItemType.Coin:
                    itemScript.AddMoney(1);
                    break;
                case ItemType.item1:
                    print("Other item picked");
                    StartCoroutine(itemScript.ScoreMultiplierEvent(2, 5f));
                    break;
            }
            Destroy(other.gameObject);
        }

        // If hitted a win barrier end game with win
        if (other.CompareTag("WinBarrier")) { GameManager.Instance.EndMatch(true); }
    }

    /// <summary>
    /// Handle movement and make Update cleaner
    /// </summary>
    void Movement()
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
    }

    /// <summary>
    /// Activate and perform an action
    /// </summary>
    /// <param name="actionType">What action to perform</param>
    IEnumerator DoAction(ActionType actionType)
    {
        action.Set(actionType);

        switch (actionType)
        {
            case ActionType.switchLaneLeft: // With this the wait must be after changing currentLane value
                PlayerController.Instance.anim.SetTrigger("MoveL");
                Debug.LogWarning(action.actionType.ToString());
                currentLane--;
                StartCoroutine(SwitchLane(currentLane));
                yield return new WaitForSeconds(switchLaneTime);
                break;
            case ActionType.switchLaneRight: // With this the wait must be after changing currentLane value
                PlayerController.Instance.anim.SetTrigger("MoveR");
                Debug.LogWarning(action.actionType.ToString());
                currentLane++;
                StartCoroutine(SwitchLane(currentLane));
                yield return new WaitForSeconds(switchLaneTime);
                break;
            case ActionType.Jump:
                PlayerController.Instance.anim.SetTrigger("Jump");
                StartCoroutine(DoJump());
                Debug.LogWarning(action.actionType.ToString());
                yield return new WaitForSeconds(jumpTime);
                break;
            case ActionType.Slide:
                PlayerController.Instance.anim.SetTrigger("Slide");
                Debug.LogWarning(action.actionType.ToString());
                yield return new WaitForSeconds(slideTime);
                break;
        }

        action.Reset();
    }

    /// <summary>
    /// This moves the player to another lane smoothly
    /// AI-assisted
    /// </summary>
    /// <param name="currentLane">Witch lane number to move (lane number = runningLanes index)</param>
    IEnumerator SwitchLane(int currentLane)
    {
        yield return new WaitForSeconds(0.1f);

        Vector3 startPos = transform.position;
        Vector3 targetPos = new Vector3(runningLanes[currentLane].position.x,
            transform.position.y, runningLanes[currentLane].position.z);

        float duration = switchLaneTime;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPos;
    }

    /// <summary>
    /// Makes player jump higher
    /// *AI assisted*
    /// </summary>
    /// <returns></returns>
    IEnumerator DoJump()
    {
        float startPosY = transform.position.y;
        float timer = 0f;

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / jumpDuration;

            // With sin do an arching motion
            float height = Mathf.Sin(progress * Mathf.PI) * jumpHeight;

            transform.position = new Vector3(
                transform.position.x,
                startPosY + height,
                transform.position.z
            );

            yield return null;
        }

        // Reset position
        transform.position = new Vector3(
            transform.position.x,
            startPosY,
            transform.position.z
        );
    }
}
