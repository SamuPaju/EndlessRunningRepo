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

    [SerializeField] GameObject indicator;

    private void Start()
    {
        indicator.SetActive(false);
    }

    private void Update()
    {
        if (criticalState)
        {
            timer += Time.deltaTime;

            if (timer >= recoverytime)
            {
                criticalState = false;
                indicator.SetActive(false);
                PlayerController.Instance.anim.SetBool("Injured", false);
            }
        }
    }

    /// <summary>
    /// Enter into critical state
    /// </summary>
    public void EnterCriticalState()
    {
        if (criticalState)
        {
            print("Death");
        }
        else
        {
            criticalState = true;
            indicator.SetActive(true);
            PlayerController.Instance.anim.SetBool("Injured", true);
            timer = 0;
        }
    }
}
