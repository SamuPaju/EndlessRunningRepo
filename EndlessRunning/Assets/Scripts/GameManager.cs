using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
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
    public int coins; 
    public int evades; // Number of evades made
    public int crashes; // Number of crashes made (this lowers the score)

    [Header("Other important settings")]
    public float realtime; // Used in checking the real time that has passed in current run
    public int levelNumber = 0;

    public Volume globalVolume;


    [HideInInspector] public bool gameOver = false;

    [Header("Debug")]
    public bool endMatch;
    public int matchEndTime = 5;
    GUIStyle style = new GUIStyle();


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;

        style.fontSize = 32;
    }

    private void Start()
    {
        // Make sure times are zero at start
        realtime = 0;
        gameTime = 0;

        // Make sure menus are closed and it also makes sure some stuff are set correctly (like time scale or audio)
        CloseMenus();

        // Make sure level umber is set
        if (levelNumber == 0)
            Debug.LogError("PLACE A LEVEL NUMBER IN GameManager!");
    }

    private void Update()
    {
        realtime += Time.deltaTime;
        gameTime += Time.deltaTime * multiplier;

        // Pause menu
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!pause)
                OpenMenu(1);
            else CloseMenus();
        }

        // Debug stuff
#if UNITY_EDITOR
        // Level ending testing
        if (endMatch && realtime >= matchEndTime)
        {
            EndMatch(false);
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            AudioManager.Instance.SetMusicArea(AreaMusic.CITY);
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            AudioManager.Instance.SetMusicArea(AreaMusic.FOREST);
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            AudioManager.Instance.SetMusicArea(AreaMusic.RUINS);
        }
#endif
    }

    /// <summary>
    /// End match by showing correct game over screen
    /// </summary>
    /// <param name="win">Win/Lose</param>
    public void EndMatch(bool win)
    {
        if (win)
            OpenMenu(2);
        else OpenMenu(3);
    }

    /// <returns>The score of the player</returns>
    public int CalculateScore()
    {
        score = gameTime * 10;
        score += coins * 5;
        score += evades * 2;
        score -= crashes * 10;

        return (int)score;
    }

    /// <summary>
    /// Opens wanted menu
    /// </summary>
    /// <param name="menuNumber">Menu number tells which menu to open (1 = Pause, 2 = Win, 3 = Game Over)</param>
    void OpenMenu(int menuNumber)
    {
        int score = CalculateScore();
        AudioManager.Instance.StopMusic();

        switch (menuNumber)
        {
            case 1:
                pauseMenuScreen.SetActive(true);
                break;
            case 2:
                winMenuScreen.SetActive(true);
                gameOver = true;

                AudioManager.Instance.PlayOneShot(FMODEvents.Instance.winFanfare, Camera.main.transform.position);
                
                if (score > SaveSystem.Instance.GetLevelHighScore(levelNumber))
                    winScoreText.text = "NEW HIGH SCORE: " + score;
                else
                    winScoreText.text = "Your score: " + score;

                // Complete a specific level (not endless)
                if (!LevelManager.Instance.proceduralGeneration) 
                {
                    SaveSystem.Instance.CompleteLevel(levelNumber, score);
                    SaveSystem.Instance.SaveGame();
                }
                break;
            case 3:
                gameOverMenuScreen.SetActive(true);
                gameOver = true;

                // Play lose sound if single player game over
                if (!multiplayer && !LevelManager.Instance.proceduralGeneration)
                    AudioManager.Instance.PlayOneShot(FMODEvents.Instance.gameOver, Camera.main.transform.position);
                // Else play somewhat neutral game end sound
                else
                    AudioManager.Instance.PlayOneShot(FMODEvents.Instance.gameEnd, Camera.main.transform.position);

                if (!multiplayer)
                {
                    // Save endless mode progress
                    if (LevelManager.Instance.proceduralGeneration) 
                    {
                        if (score > SaveSystem.Instance.GetLevelHighScore())
                            gameOverScoreText.text = "NEW HIGH SCORE: " + score;
                        else
                            gameOverScoreText.text = "Your score: " + score;

                        SaveSystem.Instance.CompleteLevel(score);
                        SaveSystem.Instance.SaveGame();
                    }
                    else gameOverScoreText.text = "";
                }
                // If multiplayer is on do this when one player loses
                else
                {
                    LevelManager.Instance.mapPieceSpeed = 0;
                    AudioManager.Instance.ChangeMusic(FMODEvents.Instance.menuMusic);
                    GetComponent<MultiplayerSyncer>().PlayerDie();                    
                }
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
    /// Close all menus and set necessary setting right
    /// </summary>
    public void CloseMenus()
    {
        pauseMenuScreen.SetActive(false);
        winMenuScreen.SetActive(false);
        gameOverMenuScreen.SetActive(false);

        if (!multiplayer) Time.timeScale = 1;
        pause = false;
        AudioManager.Instance.PlayMusic();
    }

    /// <summary>
    /// Returns player to main menu or multiplayer menu if multiplayer is on
    /// </summary>
    public void ReturnMainMenu() => SceneManager.LoadScene(multiplayer ? 2 : 0);

    /// <summary>
    /// Restarts the current level
    /// </summary>
    public void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    /// <summary>
    /// This is for those UI buttons that cannot (at least easily) play sound straight from their basic onClick method.
    /// So this is just added as another onClick method.
    /// </summary>
    public void PlayButtonPressSound() => AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);

    private void OnDestroy()
    {
        // Just in case reset this value when this object is destroyed
        Time.timeScale = 1;
    }
}
