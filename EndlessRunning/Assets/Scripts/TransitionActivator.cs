using UnityEngine;

public class TransitionActivator : MonoBehaviour
{
    [Tooltip("If this is true it doesn't matter what you select in track and skyboxIndex variables.")] 
    public bool random;
    public AreaMusic track;

    // Possible skybox changes
    [SerializeField] Material[] skyboxes;
    public int skyboxIndex;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (random)
            {
                AudioManager.Instance.SetMusicArea(RandomTrack());
                RenderSettings.skybox = skyboxes[Random.Range(0, skyboxes.Length)];
            }
            else
            {
                AudioManager.Instance.SetMusicArea(track);
                RenderSettings.skybox = skyboxes[skyboxIndex];
            }

            
            DynamicGI.UpdateEnvironment();
        }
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
