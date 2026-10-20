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

    // Maybe combination of time or disance and money/score.


    float gameTime;
    GUIStyle style = new GUIStyle();


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        Instance = this;

        style.fontSize = 32;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        gameTime += Time.deltaTime;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(0, 0, 250, 100),"Time: " + gameTime.ToString(), style);
    }
}
