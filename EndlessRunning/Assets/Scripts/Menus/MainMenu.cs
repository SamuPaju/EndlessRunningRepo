using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject startScreen;
    public GameObject gamemodeSelection;
    public GameObject levelSelection;
    public GameObject settingsBox;

    public TMP_Text endlessHighScoreText;

    private void Start()
    {
        AudioManager.Instance.ChangeMusic(FMODEvents.Instance.menuMusic);
        endlessHighScoreText.text = $"High Score: {SaveSystem.Instance.GetLevelHighScore()}";
    }

    public void OpenStartScreen()
    {
        startScreen.SetActive(true);
        gamemodeSelection.SetActive(false);
        levelSelection.SetActive(false);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
    public void OpenGamemodeScreen()
    {
        startScreen.SetActive(false);
        gamemodeSelection.SetActive(true);
        levelSelection.SetActive(false);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);

    }
    public void OpenLevelsScreen()
    {
        startScreen.SetActive(false);
        gamemodeSelection.SetActive(false);
        levelSelection.SetActive(true);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }

    public void OpenSettings()
    {
        settingsBox.SetActive(true);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
    public void CloseSettings()
    {
        settingsBox.SetActive(false);
        AudioManager.Instance.SaveAudioVolumes(); // Make sure volumes are saved when closing settings box
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }

    public void StartGame(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
    public void StartGame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }

    public void QuitGame()
    {
        SaveSystem.Instance.SaveGame();
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);


#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
