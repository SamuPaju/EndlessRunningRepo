using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    public Animator anim;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;

        anim = GetComponentInChildren<Animator>();
    }
}
