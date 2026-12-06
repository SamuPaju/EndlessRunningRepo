using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{
    [field: Header("Music")]
    [field: SerializeField] public EventReference menuMusic { get; private set; }
    [field: SerializeField] public EventReference areaMusic { get; private set; }

    [field: Header("Game End SFX")]
    [field: SerializeField] public EventReference winFanfare { get; private set; }
    [field: SerializeField] public EventReference gameEnd { get; private set; }
    [field: SerializeField] public EventReference gameOver { get; private set; }

    [field: Header("Player SFX")]
    [field: SerializeField] public EventReference playerFootsteps {  get; private set; }
    [field: SerializeField] public EventReference crash {  get; private set; }
    [field: SerializeField] public EventReference jump {  get; private set; }
    [field: SerializeField] public EventReference slide {  get; private set; }

    [field: Header("Interactables SFX")]
    [field: SerializeField] public EventReference coinCollected { get; private set; } // field: cause the get set thing
    [field: SerializeField] public EventReference itemCollected { get; private set; }

    [field: Header("UI SFX")]
    [field: SerializeField] public EventReference buttonClick { get; private set; }

    public static FMODEvents Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        Instance = this;
    }
}

public enum AreaMusic
{
    CITY = 0,
    FOREST = 1,
    RUINS = 2
}
