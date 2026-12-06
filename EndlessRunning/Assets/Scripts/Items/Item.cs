using UnityEngine;

/// <summary>
/// Rotates and moves item objects
/// </summary>
public class Item : MonoBehaviour
{
    public float rotationSpeed;
    public ItemType itemType;

    private float startPosY;

    void Start()
    {
        startPosY = transform.position.y;
    }

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        // With sin do a bouncing motion
        transform.position = new Vector3(
        transform.position.x,
        startPosY + Mathf.Sin(Time.time * 2f) * 0.25f,  // 2f = speed, 0.25f = amplitude
        transform.position.z
        );
    }
}
