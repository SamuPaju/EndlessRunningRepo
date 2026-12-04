using UnityEngine;

/// <summary>
/// Health system will work so that player can get hit once (getting into critical state). If player hits something else while in 
///  critical state, player dies complitely. After a moment critical state goes away.
/// </summary>
public class PlayerHealth : MonoBehaviour
{

    bool criticalState; // After getting hit once
    public float recoverytime;
    float timer;
    public bool invincible;

    [Header("Debug")]
    public bool allowDeath;
    [SerializeField] GameObject indicator;

    private void Start()
    {
        //indicator.SetActive(false);
        invincible = false;
    }

    private void Update()
    {
        // Get out of critical state after a short time
        if (criticalState)
        {
            timer += Time.deltaTime;

            if (timer >= recoverytime)
            {
                criticalState = false;
                //indicator.SetActive(false);
                PlayerController.Instance.anim.SetBool("Injured", false);
            }
        }
    }

    /// <summary>
    /// Enter into critical state and die if already in there
    /// </summary>
    public void EnterCriticalState()
    {
        // Get out if player is invincible
        if (invincible) return;

        GameManager.Instance.crashes++;

        // If already in critical state die
        if (criticalState)
        {
            if (allowDeath) GameManager.Instance.EndMatch(false);
        }
        // Else enter critical state
        else
        {
            criticalState = true;
            //indicator.SetActive(true);
            PlayerController.Instance.anim.SetBool("Injured", true);
            timer = 0;
        }
    }
}
