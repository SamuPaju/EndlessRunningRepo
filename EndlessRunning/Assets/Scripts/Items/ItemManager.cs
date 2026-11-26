using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public enum ItemType
{
    Coin,
    ScoreMultiplier,
    CoinMagnet,
    InvinciblePlayer
}

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    [Header("Flags")] // These are to stop errors or bugs from happening with multiple calls
    public bool scoreMultiplierEventFlag;
    public bool coinMagnetFlag;
    public bool invincibleFlag;

    [Header("Coin Magnet")]
    [SerializeField] float speed = 30;
    [SerializeField] float range = 10;

    [Header("Invincible player")]
    [SerializeField] float invincibleTime = 5;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
            Destroy(gameObject);
        Instance = this;
    }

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
        if (scoreMultiplierEventFlag) yield break;
        scoreMultiplierEventFlag = true;

        GameManager.Instance.multiplier = amount;
        // Add effects here
        yield return new WaitForSeconds(duration);
        // Reset / Stop event
        GameManager.Instance.multiplier = 1;

        scoreMultiplierEventFlag = false;
    }

    /// <summary>
    /// For a short time detect close enough coins and sent them to player
    /// </summary>
    public IEnumerator CoinMagnet()
    {
        if (coinMagnetFlag) yield break;
        coinMagnetFlag = true;

        float timer = 0;
        float duration = 5f;
        List<Item> items = new List<Item>(FindObjectsByType<Item>());

        while (timer < duration)
        {
            timer += Time.deltaTime;

            for (int i = items.Count - 1; i >= 0; i--) // Go backwards to prevent errors from missing reference (Because removing items from list)
            {
                Item item = items[i]; // Get the curren item in more simpler form

                // Make sure null items are removed
                if (item == null) 
                {
                    items.RemoveAt(i);
                    continue;
                }

                if (item != null && item.itemType == ItemType.Coin &&
                    Vector3.Distance(item.transform.position, PlayerController.Instance.transform.position) <= range)
                {
                    StartCoroutine(GoToPlayer(item));
                    items.RemoveAt(i);
                    //item.transform.position = PlayerController.Instance.transform.position;
                }
            }
            yield return null;
        }
        coinMagnetFlag = false;
    }
    /// <summary>
    /// Bring coin to player smoothly
    /// </summary>
    /// <param name="item">Specific coin item</param>
    IEnumerator GoToPlayer(Item item)
    {
        while (item != null) // This might stop the coroutine when object is deleted if it hasn't already done it
        {
            Transform target = PlayerController.Instance.transform;

            item.transform.position = Vector3.MoveTowards(item.transform.position,
                target.position, speed * Time.deltaTime);

            yield return null;
        }
    }

    /// <summary>
    /// Makes player invincible for a short time
    /// </summary>
    public IEnumerator InvinciblePlayer()
    {
        if (invincibleFlag) yield break;
        invincibleFlag = true;

        PlayerController.Instance.health.invincible = true;
        yield return new WaitForSeconds(invincibleTime);
        PlayerController.Instance.health.invincible = false;

        invincibleFlag = false;
    }
}
