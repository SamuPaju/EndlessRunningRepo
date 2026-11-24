using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{
    [field: Header("Music")]
    [field: SerializeField] public EventReference menuMusic { get; private set; }
    [field: SerializeField] public EventReference areaMusic { get; private set; }

    [field: Header("Player SFX")]
    [field: SerializeField] public EventReference playerFootsteps {  get; private set; }

    [field: Header("Coin SFX")]
    [field: SerializeField] public EventReference coinCollected { get; private set; } // field: cause the get set thing

    public static FMODEvents Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;
    }
}

public enum AreaMusic
{
    CITY = 0,
    FOREST = 1,
    RUINS = 2
}
