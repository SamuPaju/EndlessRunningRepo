using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct PieceSetHolder
{
    public GameObject[] mapPieceSet;
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public bool proceduralGeneration; // Comes from LevelData

    [Header("Area Pieces")]
    [Tooltip("Make sure transition pieces are in the first set!")]
    public PieceSetHolder[] allMapPieces;
    public GameObject[] levelBasedMapPieces; // Incase there is a premade level
    int arrayIndex;

    [Header("Transition Pieces")]
    //This is now in the allMapPieces variable
    //public GameObject[] transitionMapPieces; // These are placed to change the area pieces. For example from city to swamp.
        // These are meant to hide the change in pieces.
        // Like tunnels for example.
    [Tooltip("Min amount before new transition piece can be created")] 
    public int minBeforeChange;
    int piecesSinceTransition;
    [Range(0, 1)] public float chancePercentage; // Percentage change to get a transition piece.    

    [Header("Active Map Pieces")]
    [SerializeField] List<GameObject> activeMapPieces; // Created and active map pieces
    public int howManyPiecesActiveAtOnce;
    public Transform lastPieceConnectionPoint;
    public Transform deletePoint;
    int currentAreaPieceSet;

    [Space(25)]
    [SerializeField] GameObject winBarrier;
    public float mapPieceSpeed; // Be aware of chaning the speed mid game! Can cause gaps between pieces.

    /// Do the map building as a list lenght so that it is not based of time but how many pieces there are.
    /// Make sure there are no gaps.

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;
    }

    private void Start()
    {
        currentAreaPieceSet = 1; // Set the piece set out of transition pieces
    }

    private void FixedUpdate()
    {
        // This needs to be in fixed update so that there doesn't come gaps between peaces
            // Might not be the case. Needs testing.
        if (activeMapPieces.Count < howManyPiecesActiveAtOnce)
        {
            if (proceduralGeneration)
                CreateMapPiece();
            else
                CreateMapPiece(levelBasedMapPieces);
        }
    }

    private void Update()
    {
        // Check if map piece is over delete point
        for (int i = activeMapPieces.Count - 1;  i >= 0; i--)
        {
            if (activeMapPieces[i].transform.position.z < deletePoint.position.z)
            {
                DestroyMapPiece(activeMapPieces[i]);
            }
        }
    }

    /// <summary>
    /// Procedural generation
    /// </summary>
    void CreateMapPiece()
    {
        int pieceSetNumber;
        int mapPieceNumber;

        // See if transition piece next
        if (piecesSinceTransition >= minBeforeChange && UnityEngine.Random.value < chancePercentage)
        {
            pieceSetNumber = 0;
            // get transition piece
            mapPieceNumber = UnityEngine.Random.Range(0, allMapPieces[0].mapPieceSet.Length);
            piecesSinceTransition = -1; // -1 to counter the increase in the end

            // Switch to another piece set
            currentAreaPieceSet = UnityEngine.Random.Range(1, allMapPieces.Length);
        }
        // Else get a random piece from the current set
        else 
        {
            pieceSetNumber = currentAreaPieceSet;
            mapPieceNumber = UnityEngine.Random.Range(0, allMapPieces[currentAreaPieceSet].mapPieceSet.Length); 
        }        

        GameObject mapPiece = Instantiate(allMapPieces[pieceSetNumber].mapPieceSet[mapPieceNumber], 
            lastPieceConnectionPoint.position, Quaternion.identity);
        lastPieceConnectionPoint = mapPiece.transform.GetChild(0);
        activeMapPieces.Add(mapPiece);
        piecesSinceTransition++;
    }

    /// <summary>
    /// Level based piece creation
    /// </summary>
    /// <param name="levelPieces">Array of the map pieces in level</param>
    void CreateMapPiece(GameObject[] levelPieces)
    {
        // Don't try to create pieces out of index
        if (arrayIndex >= levelPieces.Length) { return; }
        // Place win barrier with some buffer
        else if (arrayIndex == levelPieces.Length - 3) 
        { 
            Instantiate(winBarrier, lastPieceConnectionPoint.position, Quaternion.identity, lastPieceConnectionPoint); 
        }
        GameObject mapPiece = Instantiate(levelPieces[arrayIndex], lastPieceConnectionPoint.position, Quaternion.identity);
        lastPieceConnectionPoint = mapPiece.transform.GetChild(0);
        activeMapPieces.Add(mapPiece);
        arrayIndex++;
    }

    void DestroyMapPiece(GameObject mapPiece)
    {
        activeMapPieces.Remove(mapPiece);
        Destroy(mapPiece);
    }
}
