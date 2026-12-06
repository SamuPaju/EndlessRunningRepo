using UnityEngine;

/// <summary>
/// Move map pieces back
/// </summary>
public class MapPiece : MonoBehaviour
{
    void Update()
    {
        transform.Translate(0, 0, -LevelManager.Instance.mapPieceSpeed * Time.deltaTime);
    }
}
