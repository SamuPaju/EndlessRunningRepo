using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public enum ItemType
{
    Coin,
    Item1,
    CoinMagnet
}

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
            Destroy(Instance);
        Instance = this;
    }

    /// Maybe put some flags (in here now) to prevent multiple item event at the same time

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

    public IEnumerator CoinMagnet()
    {
        // Get all coins

        // in foreach loop check if they are close enough to player
        // if are, bring them little closer to player

        float timer = 0;
        float duration = 5f;
        List<Item> items = new List<Item>(FindObjectsByType<Item>());

        while (timer < duration)
        {
            timer += Time.deltaTime;

            for (int i = items.Count - 1; i >= 0; i--)
            {
                Item item = items[i];

                if (item == null)
                {
                    items.RemoveAt(i);
                    continue;
                }

                if (item != null && item.itemType == ItemType.Coin &&
                    Vector3.Distance(item.transform.position, PlayerController.Instance.transform.position) <= 10)
                {
                    StartCoroutine(GoToPlayer(item));
                    items.RemoveAt(i);
                    //item.transform.position = PlayerController.Instance.transform.position;
                }
            }
            yield return null;
        }
    }
    IEnumerator GoToPlayer(Item item)
    {
        float speed = 25;

        while (item != null)
        {
            Transform target = PlayerController.Instance.transform;

            item.transform.position = Vector3.MoveTowards(item.transform.position,
                target.position, speed * Time.deltaTime);

            yield return null;
        }
    }
}
