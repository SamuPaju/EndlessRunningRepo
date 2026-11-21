using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject startScreen;
    public GameObject gamemodeSelection;
    public GameObject levelSelection;

    TextMeshProUGUI button;


    private void Start()
    {
        OpenStartScreen();


        
    }

    public void OpenStartScreen()
    {
        startScreen.SetActive(true);
        gamemodeSelection.SetActive(false);
        levelSelection.SetActive(false);
    }
    public void OpenGamemodeScreen()
    {
        startScreen.SetActive(false);
        gamemodeSelection.SetActive(true);
        levelSelection.SetActive(false);
    }
    public void OpenLevelsScreen()
    {
        startScreen.SetActive(false);
        gamemodeSelection.SetActive(false);
        levelSelection.SetActive(true);
    }

    public void StartGame(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void QuitGame()
    {
        SaveSystem.Instance.SaveGame();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
