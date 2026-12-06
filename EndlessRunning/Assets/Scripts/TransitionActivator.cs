using UnityEngine;

/// <summary>
/// This is found in transition pieces and switches area track and skybox with given values
/// </summary>
public class TransitionActivator : MonoBehaviour
{
    [Tooltip("If this is true it doesn't matter what you select in track and skyboxIndex variables.")] 
    public bool random;
    public AreaMusic track;

    public int skyboxIndex;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (random)
            {
                AtmosphereManager.Instance.SwitchAreaRandom();
            }
            else
            {
                AtmosphereManager.Instance.SwitchArea(track, skyboxIndex);
            }
        }
    }

    
}
