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
    [Tooltip("Make sure transition pieces are in the first set!")]public PieceSetHolder[] pieceSets;
    GameObject[][] allMapPieces;
    public GameObject[] area1MapPieces; // For example city
    public GameObject[] area2MapPieces; // For example swamp
    public GameObject[] levelBasedMapPieces; // Incase there is a premade level
    int arrayIndex;

    [Header("Transition Pieces")]
    public GameObject[] transitionMapPieces; // These are placed to change the area pieces. For example from city to swamp.
        // These are meant to hide the change in pieces.
        // Like tunnels for example.
    public int minBeforeChange; // Min amount before new transition piece can be created
    int piecesSinceTransition;
    [Range(0, 1)] public float chancePercentage; // Percentage change to get a transition piece.    

    [Header("Active Map Pieces")]
    [SerializeField] List<GameObject> activeMapPieces; // Created and active map pieces
    public int howManyPiecesActiveAtOnce;
    public Transform lastPieceConnectionPoint;
    public Transform deletePoint;
    int currentAreaPieceSet;

    [Space(25)]
    public float mapPieceSpeed; // Be aware of chaning the speed mid game! Can cause gaps between pieces.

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
        print(pieceSets[1].mapPieceSet[2]);
        allMapPieces = new GameObject[][] {transitionMapPieces, area1MapPieces, area2MapPieces};
        currentAreaPieceSet = 1;
    }

    private void FixedUpdate()
    {
        // This needs to be in fixed update so that there doesn't come gaps between peaces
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

    void CreateMapPiece()
    {
        int pieceSetNumber;
        int mapPieceNumber;

        // See if transition piece next
        if (piecesSinceTransition >= minBeforeChange && UnityEngine.Random.value < chancePercentage)
        {
            pieceSetNumber = 0;
            // get transition piece
            mapPieceNumber = UnityEngine.Random.Range(0, allMapPieces[0].Length);
            piecesSinceTransition = -1; // -1 to counter the increase in the end

            // Switch to another piece set
            currentAreaPieceSet = UnityEngine.Random.Range(1, allMapPieces.Length);
        }
        // Else get a random piece from the current set
        else 
        {
            pieceSetNumber = currentAreaPieceSet;
            mapPieceNumber = UnityEngine.Random.Range(0, allMapPieces[currentAreaPieceSet].Length); 
        }        

        GameObject mapPiece = Instantiate(allMapPieces[pieceSetNumber][mapPieceNumber], lastPieceConnectionPoint.position, Quaternion.identity);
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
