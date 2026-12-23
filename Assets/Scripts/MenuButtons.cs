using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MenuButtons : MonoBehaviour
{
    [Header("Buttons")]
    public Button[] resumeButtons;
    public Button[] restartButtons;
    public Button[] mainMenuButtons;
    public Button[] levelSelectButtons;
    public Button[] nextLevelButtons;

    [Header("Scene names ")]
    public string mainMenuScene = "MainMenu";
    public string levelSelectScene = "LevelSelect";

    private void Start()
    {
        HookAll(resumeButtons, Resume);
        HookAll(restartButtons, Restart);
        HookAll(mainMenuButtons, GoToMainMenu);
        HookAll(levelSelectButtons, GoToLevelSelect);
        HookAll(nextLevelButtons, NextLevel);

        
    }

    // Connects every button in a list to a method
    private void HookAll(Button[] buttons, UnityAction action)
    {
        foreach (Button button in buttons)
        {
            if (button != null) button.onClick.AddListener(action);
        }
    }

    // ---------- What the buttons do ----------

    private void Resume()
    {
        GameManager.Instance.Resume();

    }

    private void Restart()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    private void GoToMainMenu()
    {
        LoadScene(mainMenuScene);
    }

    private void GoToLevelSelect()
    {
        LoadScene(levelSelectScene);
    }

    private void NextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;

        if (next < SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(next);
        }
        else
        {
            LoadScene(mainMenuScene); // last level
        }
    }

    // Always unfreeze the game before changing scene
    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}