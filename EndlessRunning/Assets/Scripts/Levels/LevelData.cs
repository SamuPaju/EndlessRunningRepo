using System;
using UnityEngine;

//[Serializable]
//public struct PieceSetHolder
//{
//    public GameObject[] mapPieces;
//}

[CreateAssetMenu(fileName = "LevelData", menuName = "Own Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    [Tooltip("Does the level have a preset obstacles or is it randomly generated")] public bool proceduralGeneration;
    //public PieceSetHolder[] piecesSets;
    public GameObject[] transitionPieces;
    [Tooltip("How long player must survive to win the level")] public float levelTime;

    public GameObject[] levelMapPieces; // If not procedural generation give a list of prepared map pieces
}
