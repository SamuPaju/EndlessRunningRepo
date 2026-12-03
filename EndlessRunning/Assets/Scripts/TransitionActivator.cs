using UnityEngine;

public class TransitionActivator : MonoBehaviour
{
    [Tooltip("If this is true it doesn't matter what you select in track variable.")] 
    public bool random;
    public AreaMusic track;

    // Possible skybox changes
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (random)
            {
                AudioManager.Instance.SetMusicArea(RandomTrack());
            }
            else
                AudioManager.Instance.SetMusicArea(track);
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
