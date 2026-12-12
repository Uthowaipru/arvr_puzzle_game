using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;   
    public GameObject aboutPanel;  

    [Header("Buttons")]
    public Button playButton;
    public Button aboutButton;
    public Button quitButton;
    public Button backButton;      // the Back button inside the About panel

    [Header("Scene names (must be added in Build Profiles)")]
    public string levelSelectScene = "LevelSelect";

    private void Start()
    {

        mainPanel.SetActive(true);
        aboutPanel.SetActive(false);

        Hook(playButton, Play);
        Hook(aboutButton, OpenAbout);
        Hook(quitButton, Quit);
        Hook(backButton, CloseAbout);
    }

    // Connects a button to a method
    private void Hook(Button button, UnityAction action)
    {
        if (button != null) button.onClick.AddListener(action);
    }

    // ---------- What the buttons do ----------

    private void Play()
    {
        SceneManager.LoadScene(levelSelectScene);
    }

    private void OpenAbout()
    {
        mainPanel.SetActive(false);
        aboutPanel.SetActive(true);
    }

    private void CloseAbout()
    {
        aboutPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    private void Quit()
    {
        Debug.Log("Quit"); 

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stops Play mode in the editor
#else
        Application.Quit();
#endif
    }
}
