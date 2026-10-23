using UnityEngine;

public class LevelData : MonoBehaviour
{
    [Tooltip("How long player must survive to win the level")] public float levelTime;

    [Tooltip("Does the level have a preset obstacles or is it randomly generated")] public bool proceduralGeneration;


}
