using UnityEngine;
using UnityEngine.Rendering.Universal;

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
    Vignette vignette;
    public float vignetteIntensity;
    Animator animator; // Needed for vignette animation

    [Header("Debug")]
    public bool allowDeath;

    private void Start()
    {
        invincible = false;

        animator = GetComponent<Animator>();
        GameManager.Instance.globalVolume.profile.TryGet(out vignette);
    }

    private void Update()
    {
        // Get out of critical state after a short time
        if (criticalState)
        {
            timer += Time.deltaTime;

            if (vignette)
                vignette.intensity.value = vignetteIntensity;

            if (timer >= recoverytime)
            {
                criticalState = false;
                PlayerController.Instance.characterAnim.SetBool("Injured", false);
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
            PlayerController.Instance.characterAnim.SetBool("Injured", true);
            animator.SetTrigger("PlayEffect");
            timer = 0;
        }
    }
}
