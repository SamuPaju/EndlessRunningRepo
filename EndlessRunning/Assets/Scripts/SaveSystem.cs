using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;
    public int levelAmount = 3;
    SaveData saveData;

    readonly string filePath = $"{Application.dataPath}/saveData.json";

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

         saveData = new SaveData();
    }

    private void Start()
    {
        saveData.levelsOpen[0] = true;
        LoadGame();
    }

    private void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            ResetData();
        }
    }

    /// <summary>
    /// Check if level is completed
    /// </summary>
    /// <param name="level">Wanted level</param>
    /// <returns>Level state</returns>
    public bool CheckLevelStatus(int level)
    {
        if (level < 1 || level > levelAmount)
        {
            Debug.LogWarning("Given level out of range. Level: " + level);
            return false;
        }
        return saveData.levelsOpen[level - 1];
    }

    /// <summary>
    /// Get the high score of endless mode
    /// </summary>
    /// <returns>High score of endless mode</returns>
    public int GetLevelHighScore()
    {
        return saveData.highScoreEndless;
    }
    /// <summary>
    /// Get the high score of a specific level
    /// </summary>
    /// <param name="level">Wanted level</param>
    /// <returns>High score of a specific level</returns>
    public int GetLevelHighScore(int level)
    {
        if (level < 1 || level > levelAmount)
        {
            Debug.LogWarning("Given level out of range. Level: " + level);
            return 0;
        }
        return saveData.levelHighScores[level - 1];
    }


    /// <summary>
    /// Complete a specific level
    /// </summary>
    /// <param name="level">Completed level</param>
    /// <param name="levelScore">Score of the run</param>
    public void CompleteLevel(int level, int levelScore)
    {
        if (level < 1 || level > levelAmount)
        {
            Debug.LogWarning("Given level out of range. Level: " + level);
            return;
        }

        // Update score if it is better than old one
        if (saveData.levelHighScores[level - 1] < levelScore)
            saveData.levelHighScores[level - 1] = levelScore;

        if (level == levelAmount) return; // Make sure not to go over the array length
        else 
            saveData.levelsOpen[level] = true;
    }
    /// <summary>
    /// This is for endless mode
    /// </summary>
    /// <param name="score">Score of the run</param>
    public void CompleteLevel(int score)
    {
        // Update score if it is better than old one
        if (saveData.highScoreEndless < score)
            saveData.highScoreEndless = score;
    }


    /// <summary>
    /// Saves data to json format
    /// </summary>
    public void SaveGame()
    {
        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(filePath, json);
    }
    /// <summary>
    /// Loads saved data from json file
    /// </summary>
    void LoadGame()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            saveData = JsonUtility.FromJson<SaveData>(json);
        }
        else ResetData();
    }
    /// <summary>
    /// Resets saved data by creating a new default SaveData (Only for debug!)
    /// </summary>
    public void ResetData()
    {
        saveData = new SaveData();
        // Open first level
        saveData.levelsOpen[0] = true;
        SaveGame();
        Debug.LogWarning("Resetted values");
    }


    /// <summary>
    /// Necessary data for saving. Like score and level status.
    /// </summary>
    class SaveData
    {
        public int highScoreEndless = 0;
        public int[] levelHighScores = new int[SaveSystem.Instance.levelAmount];
        public bool[] levelsOpen = new bool[SaveSystem.Instance.levelAmount];
    }
}
