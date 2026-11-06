using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    /// Goal? Money, score, time, distance?
    /// Money: dull
    /// Score: based on what?
    /// Time: not easily changed or altered
    /// Distance: How to calculate when player not moving but the map itself
    /// How works with multiplayer

    // Maybe combination of time or disance and money/score.

    // Base score with time (more adjustable and more easily measured than distance in this game)
    //  and also more score can be gathered with "money" pickups.

    float score;


    float realTime; // Used in checking the real time that has passed in current run

    float gameTime; // used in calculating the score
    float multiplier = 1;
    public int coins; // Maybe move to player controller

    public int matchEndTime = 5;
    public bool endMatch;
    [TextArea(3, 4)] public string note;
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
        realTime += Time.deltaTime;
        gameTime += Time.deltaTime * multiplier;

        if (endMatch && realTime >= matchEndTime)
        {
            EndMatch();
        }

        // For pause menu (ONLY in single player)
        //if (Keyboard.current.oKey.wasPressedThisFrame)
        //{
        //    Time.timeScale = 0;
        //}
        //if (Keyboard.current.pKey.wasPressedThisFrame)
        //{
        //    Time.timeScale = 1;
        //}
    }

    void EndMatch()
    {
        Time.timeScale = 0;
        CalculateScore();
    }

    void CalculateScore()
    {
        score = gameTime * 10;
        score += coins * 5;
        print(score);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(0, 0, 250, 100), "Real Time: " + realTime.ToString(), style);
        GUI.Label(new Rect(0, 50, 250, 100),"Game Time: " + gameTime.ToString(), style);
    }
}

public enum ItemType
{
    Coin,
    item1
}
