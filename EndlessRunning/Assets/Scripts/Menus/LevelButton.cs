using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles locking and unlocking levels based on current save
/// </summary>
public class LevelButton : MonoBehaviour
{
    [SerializeField] int level;

    [SerializeField] GameObject lockImage;
    [SerializeField] TMP_Text highScoreText;

    Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        bool status = SaveSystem.Instance.CheckLevelStatus(level);

        if (status)
        {
            button.interactable = true;
            lockImage.SetActive(false);
            highScoreText.gameObject.SetActive(true);
            highScoreText.text = $"High Score: {SaveSystem.Instance.GetLevelHighScore(level)}";
        }
        else
        {
            button.interactable = false;
            lockImage.SetActive(true);
            highScoreText.gameObject.SetActive(false);
        }
    }
}
