using UnityEngine;

/// <summary>
/// Player Controller holds stuff that is needed by other player scripts or if there is needed a connection by other scripts
/// </summary>
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [HideInInspector] public Animator anim;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;

        anim = GetComponentInChildren<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check items and collectables
        if (other.gameObject.TryGetComponent<Item>(out Item itemScript))
        {
            switch (itemScript.itemType)
            {
                case ItemType.Coin:
                    itemScript.AddMoney(1);
                    break;
                case ItemType.item1:
                    print("Other item picked");
                    StartCoroutine(itemScript.ScoreMultiplierEvent(2, 5f));
                    break;
            }
            Destroy(other.gameObject);
        }

        // If hitted a win barrier end game with win
        if (other.CompareTag("WinBarrier")) { GameManager.Instance.EndMatch(true); }
    }
}
