using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using FMOD.Studio;


/// <summary>
/// Different type of actions
/// </summary>
enum ActionType
{
    Nothing,
    SwitchLaneLeft,
    SwitchLaneRight,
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
        actionType = ActionType.Nothing;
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
    ActionType pendingAction = ActionType.Nothing;

    public string[] obstacleTags;
    PlayerHealth playerHealth;

    [Header("Jump")]
    public float jumpHeight = 3f;
    [SerializeField] float jumpSpeed = 3f;
    [SerializeField] float jumpDuration = 0.8f;

    [Header("Switch lane")]
    [SerializeField] float switchLaneBuffer = 0.15f;


    [Header("Action timers")]
    [SerializeField] float slideTime = 1.1f;
    [SerializeField] float jumpTime = 1f;
    [SerializeField] float switchLaneTime = 0.75f;

    // Audio
    EventInstance playerFoorsteps;

    [Header("Particle effects")]
    [SerializeField] ParticleSystem runningParticles;
    [SerializeField] ParticleSystem crashParticles;

    [Header("Inputs")]
    public InputActionReference jumpAction;
    public InputActionReference slideAction;
    public InputActionReference rightAction;
    public InputActionReference leftAction;


    [SerializeField, Space(30)] GameObject indicator;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }


    private void Start()
    {
        // Start lane should be middle
        currentLane = 1;

        // Initialize EventInstance
        playerFoorsteps = AudioManager.Instance.CreateEventInstance(FMODEvents.Instance.playerFootsteps);
    }


    private void Update()
    {
        Movement();

        // If there is a pending action once first action is over, activate the pending action
        if (!action.actionActive && pendingAction != ActionType.Nothing)
        {
            StartCoroutine(DoAction(pendingAction));
            pendingAction = ActionType.Nothing;
        }

        UpdateEffects();

        //***For Debug***
        //indicator.SetActive(action.actionActive);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Wall
        if (other.CompareTag(obstacleTags[0]))
        {
            playerHealth.EnterCriticalState();
            AudioManager.Instance.PlayOneShot(FMODEvents.Instance.crash, other.transform.position);
            PlayCrashParticles();
            other.gameObject.SetActive(false);
        }
        // Slide Obstacle
        else if (other.CompareTag(obstacleTags[1]))
        {
            if (action.actionActive && action.actionType == ActionType.Slide)
            { GameManager.Instance.evades++; }
            else 
            { 
                playerHealth.EnterCriticalState();
                AudioManager.Instance.PlayOneShot(FMODEvents.Instance.crash, other.transform.position);
                PlayCrashParticles();
                other.gameObject.SetActive(false);
            }
        }
        // Jump Obstacle
        else if (other.CompareTag(obstacleTags[2]))
        {
            if (action.actionActive && action.actionType == ActionType.Jump)
            { GameManager.Instance.evades++; }
            else
            {
                playerHealth.EnterCriticalState();
                AudioManager.Instance.PlayOneShot(FMODEvents.Instance.crash, other.transform.position);
                PlayCrashParticles();
                other.gameObject.SetActive(false);
            }
        }
        // Any evade action Obstacle
        else if (other.CompareTag(obstacleTags[3]))
        {
            if (action.actionActive && action.actionType == ActionType.Jump || action.actionType == ActionType.Slide)
            { GameManager.Instance.evades++; }
            else
            {
                playerHealth.EnterCriticalState();
                AudioManager.Instance.PlayOneShot(FMODEvents.Instance.crash, other.transform.position);
                PlayCrashParticles();
                other.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Handle movement and make Update cleaner
    /// </summary>
    void Movement()
    {
        // Move to left lane
        if (leftAction.action.WasPressedThisFrame())
        {
            if (currentLane > 0)
            {
                if (!action.actionActive)
                    StartCoroutine(DoAction(ActionType.SwitchLaneLeft));
                else///Check that if done twice the value of currentLane is already changed
                {
                    if (pendingAction == ActionType.SwitchLaneRight)
                        pendingAction = ActionType.Nothing;
                    else
                        pendingAction = ActionType.SwitchLaneLeft;
                }
            }
        }
        // Move to right lane
        if (rightAction.action.WasPressedThisFrame())
        {
            if (currentLane < runningLanes.Length - 1)
            {
                if (!action.actionActive)
                    StartCoroutine(DoAction(ActionType.SwitchLaneRight));
                else///Check that if done twice the value of currentLane is already changed
                {
                    if (pendingAction == ActionType.SwitchLaneLeft)
                        pendingAction = ActionType.Nothing;
                    else
                        pendingAction = ActionType.SwitchLaneRight;
                }
            }
        }

        // Jump
        if (jumpAction.action.WasPressedThisFrame())
        {
            if (!action.actionActive)
            {
                StartCoroutine(DoAction(ActionType.Jump));
            }
            else
            {
                if (pendingAction == ActionType.Slide)
                    pendingAction = ActionType.Nothing;
                else
                    pendingAction = ActionType.Jump;
            }
        }
        // Slide
        if (slideAction.action.WasPressedThisFrame())
        {
            if (!action.actionActive)
            {
                StartCoroutine(DoAction(ActionType.Slide));
            }
            else
            {
                if (pendingAction == ActionType.Jump)
                    pendingAction = ActionType.Nothing;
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
            case ActionType.SwitchLaneLeft: // With this the wait must be after changing currentLane value
                PlayerController.Instance.characterAnim.SetTrigger("MoveL");
                currentLane--;
                TurnRunningParticles(new ParticleSystem.MinMaxCurve(5, 8));
                StartCoroutine(SwitchLane(currentLane));                
                yield return new WaitForSeconds(switchLaneTime + switchLaneBuffer);
                break;
            case ActionType.SwitchLaneRight: // With this the wait must be after changing currentLane value
                PlayerController.Instance.characterAnim.SetTrigger("MoveR");
                currentLane++;
                TurnRunningParticles(new ParticleSystem.MinMaxCurve(-8, -5));
                StartCoroutine(SwitchLane(currentLane));
                yield return new WaitForSeconds(switchLaneTime + switchLaneBuffer);
                break;
            case ActionType.Jump:
                PlayerController.Instance.characterAnim.SetTrigger("Jump");
                AudioManager.Instance.PlayOneShot(FMODEvents.Instance.jump, transform.position);
                StartCoroutine(DoJump());
                yield return new WaitForSeconds(jumpTime);
                break;
            case ActionType.Slide:
                PlayerController.Instance.characterAnim.SetTrigger("Slide");
                AudioManager.Instance.PlayOneShot(FMODEvents.Instance.slide, transform.position);
                yield return new WaitForSeconds(slideTime);
                break;
        }

        action.Reset(); /// Maybe also add this to action performing so that safe time ends little before landing
                        ///  so if player hits object while evading it counts it? Just be careful with it. Don't be too merciless.
    }

    /// <summary>
    /// Turn the particles (mainly used with switching lanes)
    /// </summary>
    /// <param name="curve">Default is (-1, 1)</param>
    void TurnRunningParticles(ParticleSystem.MinMaxCurve curve)
    {
        ParticleSystem.VelocityOverLifetimeModule velocity = runningParticles.velocityOverLifetime;

        velocity.x = curve;
    }

    /// <summary>
    /// This moves the player to another lane smoothly
    /// </summary>
    /// <param name="currentLane">Witch lane number to move (lane number = runningLanes index)</param>
    IEnumerator SwitchLane(int currentLane)
    {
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
        TurnRunningParticles(new ParticleSystem.MinMaxCurve(-1, 1));
    }

    /// <summary>
    /// Makes player jump higher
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
            float height = Mathf.Sin(progress * jumpSpeed) * jumpHeight;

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

    /// <summary>
    /// Handles moving the crash particles to right position and playing it
    /// </summary>
    void PlayCrashParticles()
    {
        crashParticles.gameObject.transform.position = new Vector3(transform.position.x,
            crashParticles.gameObject.transform.position.y, crashParticles.gameObject.transform.position.z);

        crashParticles.Play();
    }

    /// <summary>
    /// Updates audio and particle effects
    /// </summary>
    void UpdateEffects()
    {
        // Play running sound (and particle effext) if action is not active (unless switch lanes) and game is not paused
        if ((!action.actionActive || action.actionType == ActionType.SwitchLaneLeft 
            || action.actionType == ActionType.SwitchLaneRight)
            && !GameManager.Instance.pause)
        {
            PLAYBACK_STATE playbackState;
            playerFoorsteps.getPlaybackState(out playbackState);
            if (playbackState.Equals(PLAYBACK_STATE.STOPPED))
            {
                playerFoorsteps.start();
                runningParticles.Play();
            }
        }
        else
        {
            playerFoorsteps.stop(STOP_MODE.ALLOWFADEOUT);
            runningParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void OnDestroy()
    {
        // This is here to make sure this sound doesn't play after leaving this scene
        playerFoorsteps.stop(STOP_MODE.IMMEDIATE);
    }
}
