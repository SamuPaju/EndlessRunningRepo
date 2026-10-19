using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    /// Goal? Money, score, time, distance?
        /// Money: dull
        /// Score: based on what?
        /// Time: not easily changed or altered
        /// Distance: How to calculate when player not moving but the map it self
      /// How works with multiplayer


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        Instance = this;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        
    }
}
