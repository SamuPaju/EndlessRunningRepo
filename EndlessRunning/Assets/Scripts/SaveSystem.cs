using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;
    public int levelAmount = 3;
    SaveData saveData;

    string filePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        filePath = $"{Application.persistentDataPath}/saveData.json";
        saveData = new SaveData(levelAmount);
    }

    private void Start()
    {
        LoadGame();
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            ResetData();
        }
    }
#endif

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
    /// Save different audio setting
    /// </summary>
    /// <param name="volumes">Different audio volumes</param>
    public void SaveAudio(float[] volumes)
    {
        if (volumes.Length != saveData.audioVolumes.Length)
        {
            Debug.LogWarning("Couldn't save audio due to incorrect amount of volumes: " + volumes.Length);
            return;
        }

        saveData.audioVolumes = volumes;
        SaveGame();
    }


    /// <summary>
    /// Saves data to json format
    /// </summary>
    public void SaveGame()
    {
        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(filePath, json);
    }
    /// <summary>
    /// Loads saved data from json file
    /// </summary>
    void LoadGame()
    {
        try
        {
            string json = File.ReadAllText(filePath);
            saveData = JsonUtility.FromJson<SaveData>(json);
            AudioManager.Instance.SetAudioVolumes(saveData.audioVolumes);
        }
        catch(System.Exception e)
        {
            Debug.LogWarning("Loading failed due to this error: " + e + "\nResetted file.");
            ResetData();
            AudioManager.Instance.SetAudioVolumes(saveData.audioVolumes);
        }
    }
    /// <summary>
    /// Resets saved data by creating a new default SaveData (Only for debug!)
    /// </summary>
    public void ResetData()
    {
        saveData = new SaveData(levelAmount);
        SaveGame();
        Debug.LogWarning("Resetted values");
    }


    /// <summary>
    /// Necessary data for saving. Like score and level status.
    /// </summary>
    [System.Serializable]
    class SaveData
    {
        public int highScoreEndless = 0;
        public int[] levelHighScores;
        public bool[] levelsOpen;

        /// <summary>
        /// This hold different audio volumes (0 = Master, 1 = Music, 2 = SFX, 3 = UI)
        /// </summary>
        public float[] audioVolumes = { 0.5f, 0.5f, 0.5f, 0.5f };

        /// <summary>
        /// Constructor
        /// </summary>
        public SaveData(int levelAmount)
        {
            levelHighScores = new int[levelAmount];
            levelsOpen = new bool[levelAmount];

            levelsOpen[0] = true;
        }
    }
}
