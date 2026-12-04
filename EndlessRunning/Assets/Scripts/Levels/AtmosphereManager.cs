using UnityEngine;

public class AtmosphereManager : MonoBehaviour
{
    public static AtmosphereManager Instance;
    
    [Header("Starting values")]
    [SerializeField] AreaMusic track;
    [SerializeField] int skyboxNumber = 0;

    [Space(20)]
    public Material[] skyboxes;

    // For debug
    [SerializeField] bool keepStartingValues;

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
        SwitchArea(track, skyboxNumber);
    }

    public void SwitchArea(AreaMusic musicTrack, int skyboxIndex)
    {
        if (keepStartingValues)
            return;

        if (skyboxIndex > skyboxes.Length - 1)
            return;

        AudioManager.Instance.SetMusicArea(musicTrack);
        RenderSettings.skybox = skyboxes[skyboxIndex];
    }

    public void SwitchAreaRandom()
    {
        if (keepStartingValues)
            return;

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
