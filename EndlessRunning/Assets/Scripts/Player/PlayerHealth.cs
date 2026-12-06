using System.Collections;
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
    [HideInInspector] public bool invincible;
    [HideInInspector] public bool iFrames;
    public float IFramesTime = 0.5f;
    Vignette vignette;
    [HideInInspector] public float vignetteIntensity;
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

            // Apply vignetteIntensity which is changed in the vignette animation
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
        if (invincible || iFrames) return;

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

            // Don't allow player to die right after taking a hit
            StartCoroutine(IFrames());
        }
    }

    /// <summary>
    /// This stops player from dying instnatly by giving them i frames
    /// </summary>
    /// <returns></returns>
    IEnumerator IFrames()
    {
        iFrames = true;
        yield return new WaitForSeconds(IFramesTime);
        iFrames = false;
    }
}
