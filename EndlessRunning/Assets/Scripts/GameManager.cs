using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

    [Header("Pause menu")]
    public bool pause;
    public bool multiplayer;
    public GameObject pauseMenuScreen;

    [Header("Score")]
    float score;
    float gameTime; // used in calculating the score
    public float multiplier = 1;
    public int coins; // Maybe move to player controller

    public int matchEndTime = 5;

    [Header("Debug")]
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
        PauseMenu(false);
    }

    private void Update()
    {
        gameTime += Time.deltaTime * multiplier;

        // Level ending
        if (endMatch && Time.time >= matchEndTime)
        {
            EndMatch();
        }

        // Pause menu
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            pause = !pause;
            PauseMenu(pause);
        }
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

    /// <summary>
    /// Turn on and off the pause menu
    /// </summary>
    /// <param name="active">True to turn pause menu on</param>
    public void PauseMenu(bool active)
    {
        pauseMenuScreen.SetActive(active);

        // ONLY in single player
        if (!multiplayer)
        {
            if (active)
                Time.timeScale = 0;
            else
                Time.timeScale = 1;
        }
        /// Remember to take out controls utleast in multiplayer (Don't know if it needs to be done in singleplayer)

        pause = active; // This is here so the button in pause menu also changes the pause value
    }

    /// <summary>
    /// Returns player to main menu
    /// </summary>
    public void ReturnMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(0, 0, 250, 100),"Time with Time.time: " + Time.time.ToString(), style);
        GUI.Label(new Rect(0, 50, 250, 100),"Game Time: " + gameTime.ToString(), style);
    }
}

public enum ItemType
{
    Coin,
    item1
}
