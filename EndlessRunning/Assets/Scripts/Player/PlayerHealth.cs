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
            timer = 0;
        }
    }
}
