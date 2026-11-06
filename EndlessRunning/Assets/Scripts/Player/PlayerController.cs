using UnityEngine;

/// <summary>
/// Player Controller holds stuff that is needed by other player scripts or if there is needed a connection by other scripts
/// </summary>
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [HideInInspector] public Animator anim;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;

        anim = GetComponentInChildren<Animator>();
    }
}
