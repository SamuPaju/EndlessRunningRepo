using UnityEngine;

/// <summary>
/// Used to switch area music and skybox
/// </summary>
public class AtmosphereManager : MonoBehaviour
{
    public static AtmosphereManager Instance;
    
    [Header("Starting values")]
    [SerializeField] AreaMusic track;
    [SerializeField] int skyboxNumber = 0;

    [Space(20)]
    public Material[] skyboxes;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }

    private void Start()
    {
        // Start with values given in inspector
        SwitchArea(track, skyboxNumber);
    }

    /// <summary>
    /// Switches to given area track and skybox
    /// </summary>
    /// <param name="musicTrack"></param>
    /// <param name="skyboxIndex"></param>
    public void SwitchArea(AreaMusic musicTrack, int skyboxIndex)
    {
        if (skyboxIndex > skyboxes.Length - 1 || skyboxIndex < 0)
            return;

        AudioManager.Instance.SetMusicArea(musicTrack);
        RenderSettings.skybox = skyboxes[skyboxIndex];
    }

    /// <summary>
    /// Switches to random area track and random skybox
    /// </summary>
    public void SwitchAreaRandom()
    {
        AudioManager.Instance.SetMusicArea(RandomTrack());
        RenderSettings.skybox = skyboxes[Random.Range(0, skyboxes.Length)];
    }

    /// <returns>Random area music track</returns>
    AreaMusic RandomTrack()
    {
        int trackIndex = Random.Range(0, 3);

        switch (trackIndex)
        {
            case 0:
                return AreaMusic.CITY;
            case 1:
                return AreaMusic.FOREST;
            case 2:
                return AreaMusic.RUINS;
            default:
                return AreaMusic.CITY;
        }
    }
}
