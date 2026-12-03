using UnityEngine;

/// <summary>
/// Used for rotaiting and moving item effects
/// </summary>
public class ItemEffectMover : MonoBehaviour
{
    public float speed = 100;
    private void Update()
    {
        transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}
