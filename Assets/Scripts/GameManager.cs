using UnityEngine;
using UnityEngine.InputSystem;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // lets other scripts say GameManager.Instance

    public GameObject winPanel, tipsPanel, pausePanel;

    private bool hasKey = false;
    private bool hasWon = false;
    private bool isPaused = false;


    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f; // make sure the game is running after a restart
    }
    public void Start()
    {
        pausePanel.SetActive(false);
        tipsPanel.SetActive(false);
        winPanel.SetActive(false);
    }

    private void Update()
    {
        // Escape (keyboard) or Start (gamepad) opens and closes the pause menu
        bool pressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                    || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

        if (pressed && !hasWon)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    // ---------- Pause ----------

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // freezes the game

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // ---------- Win condition ----------



    // Called by the key when the player picks it up
    public void CollectKey()
    {
        hasKey = true;
    }

    // Called by the door when the player touches it
    public void ReachDoor()
    {
        // The win condition 
        if (hasKey && !hasWon)
        {
            Win();
        }

        else
        {
            Tips();
        }
    }

    private void Win()
    {
        hasWon = true;
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f; // freezes the game

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Tips()
    {
        Debug.Log("Touched");
        if (winPanel != null) tipsPanel.SetActive(true);
    }

    public void LeaveDoor()
    {
        Debug.Log("left");
        tipsPanel.SetActive(false);
    }
}
