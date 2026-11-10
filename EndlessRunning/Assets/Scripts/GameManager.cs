using TMPro;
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

    [Header("Menus")]
    public bool pause;
    public bool multiplayer;
    public GameObject pauseMenuScreen;
    public GameObject winMenuScreen;
    public TextMeshProUGUI winScoreText;
    public GameObject gameOverMenuScreen;
    public TextMeshProUGUI gameOverScoreText;

    [Header("Score")]
    public float multiplier = 1;
    float score;
    float gameTime; // Used in calculating the score
    float realtime; // Used in checking the real time that has passed in current run
    public int coins; /// Maybe move to player controller
    public int evades; // Nuber of evades made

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
        // Make sure times are zero at start
        realtime = 0;
        gameTime = 0;
        CloseMenus();
    }

    private void Update()
    {
        realtime += Time.deltaTime;
        gameTime += Time.deltaTime * multiplier;

        // Level ending
        if (endMatch && realtime >= matchEndTime)
        {
            EndMatch(false);
        }

        // Pause menu
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!pause)
                OpenMenu(1);
            else CloseMenus();
        }
    }

    public void EndMatch(bool win)
    {
        if (win)
            OpenMenu(2);
        else OpenMenu(3);
    }

    int CalculateScore()
    {
        score = gameTime * 10;
        score += coins * 5;
        score += evades * 2;

        /// Add more score based on evades made

        print(score);
        return (int)score;
    }

    /// <summary>
    /// Opens wanted menu
    /// </summary>
    /// <param name="menuNumber">Menu number tells which menu to open (1 = Pause, 2 = Win, 3 = Game Over)</param>
    public void OpenMenu(int menuNumber)
    {
        switch (menuNumber)
        {
            case 1:
                pauseMenuScreen.SetActive(true);
                break;
            case 2:
                winMenuScreen.SetActive(true);
                winScoreText.text = "Your score: " + CalculateScore();
                break;
            case 3:
                gameOverMenuScreen.SetActive(true);
                gameOverScoreText.text = "Your score: " + CalculateScore();
                break;
            default:
                Debug.LogError("Improper menu number given!");
                break;
        }

        /// Remember to take out controls utleast in multiplayer (Don't know if it needs to be done in singleplayer)

        if (!multiplayer) Time.timeScale = 0;
        pause = true;
    }
    /// <summary>
    /// Close all menus
    /// </summary>
    public void CloseMenus()
    {
        pauseMenuScreen.SetActive(false);
        winMenuScreen.SetActive(false);
        gameOverMenuScreen.SetActive(false);

        if (!multiplayer) Time.timeScale = 1;
        pause = false;
    }

    /// <summary>
    /// Returns player to main menu
    /// </summary>
    public void ReturnMainMenu()
    {
        SceneManager.LoadScene(0);
    }
    /// <summary>
    /// Restarts the level
    /// </summary>
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(0, 0, 250, 100),"Real Time: " + realtime.ToString(), style);
        GUI.Label(new Rect(0, 50, 250, 100),"Game Time: " + gameTime.ToString(), style);
    }
}
