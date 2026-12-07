using UnityEngine;

/// <summary>
/// Move and rotate obstacles
/// </summary>
public class MovingObstacle : MonoBehaviour
{
    [Header("Chooce proper axis")]
    public float rotationSpeedx = 0;
    public float rotationSpeedy = 0;
    public float rotationSpeedz = 0;

    [Space(20)] public float baseMoveSpeed = 5;
    public Transform moveObject;

    private void Update()
    {
        if (GameManager.Instance.gameOver)
            return;

        transform.Rotate(-rotationSpeedx * Time.deltaTime, -rotationSpeedy * Time.deltaTime, -rotationSpeedz * Time.deltaTime);

        moveObject.Translate(0, 0, -baseMoveSpeed * Time.deltaTime);
    }
}
