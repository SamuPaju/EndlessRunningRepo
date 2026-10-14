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
    [Range(0, 1)] public float chancePercentage; // Percentage change to get a transition piece.

    [Space(15)]
    public Transform createPoint;
    public Transform deletePoint;


    [Header("Active Map Pieces")]
    [SerializeField] List<GameObject> activeMapPieces; // Created and active map pieces
    public int howManyPiecesActiveAtOnce;

    [Space(20)]
    public float mapPieceSpeed;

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

    private void Update()
    {
        ///---------------------------
        /// Maybe to get better accuracity I could use the same trick as with the dungeon builder (connecting rooms with points)
        ///---------------------------
        if (activeMapPieces.Count < howManyPiecesActiveAtOnce)
        {
            CreateMapPiece();
        }
        
        
        // Check if map piece is over delete point
        for (int i = activeMapPieces.Count - 1;  i >= 0; i--)
        {
            if (activeMapPieces[i].transform.position.z < deletePoint.position.z)
            {
                DestroyMapPiece(activeMapPieces[i]);
            }
        }
    }

    void CreateMapPiece()
    {
        GameObject mapPiece = Instantiate(area1MapPieces[0], createPoint.position, Quaternion.identity);
        activeMapPieces.Add(mapPiece);
    }

    void DestroyMapPiece(GameObject mapPiece)
    {
        activeMapPieces.Remove(mapPiece);
        Destroy(mapPiece);
    }
}
