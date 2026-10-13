using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Area Pieces")]
    public GameObject[] area1MapPieces; // For example city
    public GameObject[] area2MapPieces; // For example swamp

    [Header("Transition Pieces")]
    public GameObject[] transitionMapPieces; // These are placed to change the area pieces. For example from city to swamp.
        // These are meant to hide the change in pieces.
        // Like tunnels for example.
    public int minBeforeChance; // Min amount before new transition piece can be created
    public float chancePercentage; // Percentage change to get a transition piece.

    [Space(15)]
    public GameObject createPoint;
    public GameObject deletePoint;


    List<GameObject> mapPieces; // Created and active map pieces

    /// Do the map building as a list lenght so that it is not based of time but how many pieces there are.
    /// Make sure there are no gaps.

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(BuildMap());
    }

    /// <summary>
    /// Keep map builded as needed 
    /// </summary>
    IEnumerator BuildMap()
    {
        yield return null;
    }
}
