using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This is to make 2D arrays/lists show in inspector
/// </summary>
[Serializable]
public struct PieceSetHolder
{
    public GameObject[] mapPieceSet;
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public bool proceduralGeneration;

    [Header("Area Pieces")]
    [Tooltip("Make sure transition pieces are in the first set!")]
    public PieceSetHolder[] allMapPieces;
    public GameObject[] levelBasedMapPieces; // Here premade level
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
    [SerializeField] GameObject winBarrierPrefab;
    public float mapPieceSpeed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        Instance = this;
    }

    private void Start()
    {
        if (proceduralGeneration) currentAreaPieceSet = 1; // Set the piece set out of transition pieces

        // I don't know why these are here, but they are and they work, so I don't touch them
        AudioManager.Instance.ChangeMusic(FMODEvents.Instance.areaMusic);
        AudioManager.Instance.SetMusicArea(AreaMusic.CITY);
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

        // If proceduralgeneration is on make the level harder as time goes on
        if (!GameManager.Instance.gameOver && proceduralGeneration)
        {
            if (GameManager.Instance.realtime > 600) mapPieceSpeed = 65;
            else if (GameManager.Instance.realtime > 450) mapPieceSpeed = 60;
            else if (GameManager.Instance.realtime > 390) mapPieceSpeed = 50;
            else if (GameManager.Instance.realtime > 330) mapPieceSpeed = 40;
            else if (GameManager.Instance.realtime > 270) mapPieceSpeed = 30;
            else if (GameManager.Instance.realtime > 210) mapPieceSpeed = 29;
            else if (GameManager.Instance.realtime > 150) mapPieceSpeed = 27;
            else if (GameManager.Instance.realtime > 120) mapPieceSpeed = 26;
            else if (GameManager.Instance.realtime > 90) mapPieceSpeed = 24;
            else if (GameManager.Instance.realtime > 60) mapPieceSpeed = 23;
            else if (GameManager.Instance.realtime > 30) mapPieceSpeed = 21;
        }
    }

    /// <summary>
    /// Procedural generation based piece creation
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
            Instantiate(winBarrierPrefab, lastPieceConnectionPoint.position, Quaternion.identity, lastPieceConnectionPoint); 
        }
        // Activate next map piece in the array
        GameObject mapPiece = levelPieces[arrayIndex];
        mapPiece.transform.position = lastPieceConnectionPoint.position;
        mapPiece.SetActive(true);

        // Update values
        lastPieceConnectionPoint = mapPiece.transform.GetChild(0);
        activeMapPieces.Add(mapPiece);
        arrayIndex++;
    }

    // Destroy or hide map pieces
    void DestroyMapPiece(GameObject mapPiece)
    {
        activeMapPieces.Remove(mapPiece);
        if (proceduralGeneration)
            Destroy(mapPiece);
        else
            mapPiece.SetActive(false);
    }
}
