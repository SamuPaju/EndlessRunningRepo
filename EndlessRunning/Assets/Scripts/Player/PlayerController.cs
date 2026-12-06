using UnityEngine;

/// <summary>
/// Player Controller holds stuff that is needed by other player scripts or if there is needed a connection by other scripts
/// </summary>
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [Header("Components")]
    public Animator characterAnim;
    [HideInInspector] public PlayerHealth health;

    [Header("Particles and effects")]
    [SerializeField] ParticleSystem coinCollectParticles;
    [SerializeField] GameObject coinMagnetEffect;
    [SerializeField] GameObject invulnerabilityEffect;
    [SerializeField] GameObject scoreMultiplierEffect;


    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;

        //anim = GetComponentInChildren<Animator>();    // Can't do this anymore with multiple animators
        health = GetComponent<PlayerHealth>();
    }

    /// <summary>
    /// Handles collisions between player and other (For example items and win barrier)
    /// </summary>
    /// <param name="other">Collided object</param>
    private void OnTriggerEnter(Collider other)
    {
        // Check items and collectables
        if (other.gameObject.TryGetComponent<Item>(out Item itemScript))
        {
            switch (itemScript.itemType)
            {
                case ItemType.Coin:
                    ItemManager.Instance.AddMoney(1);
                    AudioManager.Instance.PlayOneShot(FMODEvents.Instance.coinCollected, other.transform.position);
                    coinCollectParticles.Play();
                    break;
                case ItemType.ScoreMultiplier:
                    StartCoroutine(ItemManager.Instance.ScoreMultiplierEvent(2, 5f, scoreMultiplierEffect));
                    AudioManager.Instance.PlayOneShot(FMODEvents.Instance.itemCollected, other.transform.position);
                    break;
                case ItemType.CoinMagnet:
                    StartCoroutine(ItemManager.Instance.CoinMagnet(coinMagnetEffect));
                    AudioManager.Instance.PlayOneShot(FMODEvents.Instance.itemCollected, other.transform.position);
                    break;
                case ItemType.InvinciblePlayer:
                    StartCoroutine(ItemManager.Instance.InvinciblePlayer(invulnerabilityEffect));
                    AudioManager.Instance.PlayOneShot(FMODEvents.Instance.itemCollected, other.transform.position);
                    break;
            }
            Destroy(other.gameObject);
        }

        // If hitted a win barrier end game with win
        if (other.CompareTag("WinBarrier")) { GameManager.Instance.EndMatch(true); }
    }
}
