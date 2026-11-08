using System.Collections;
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

    // Here add functions for different items and collectables
    /// <summary>
    /// Add coins to game manager
    /// </summary>
    /// <param name="amount"></param>
    public void AddMoney(int amount)
    {
        GameManager.Instance.coins += amount;
    }

    /// <summary>
    /// Do an event where player gets more score for a limited time
    /// </summary>
    /// <param name="amount">What multiplier should be (1 is default, 2 is double)</param>
    /// <param name="duration">How many seconds</param>
    public IEnumerator ScoreMultiplierEvent(float amount, float duration)
    {
        GameManager.Instance.multiplier = amount;
        // Add effects here
        yield return new WaitForSeconds(duration);
        // Reset / Stop event
        GameManager.Instance.multiplier = 1;
    }

    public void CoinMagnet()
    {
        // Get all coins

        // in foreach loop check if they are close enough to player
            // if are, bring them little closer to player
    }


}
