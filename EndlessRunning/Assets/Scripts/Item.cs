using UnityEngine;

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

        // This "bounce" code is from AI
        transform.position = new Vector3(
        transform.position.x,
        startPosY + Mathf.Sin(Time.time * 2f) * 0.25f,
        transform.position.z
    );
    }

    // Here add functions for different items
}
