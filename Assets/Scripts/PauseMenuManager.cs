using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// pause and freeze the game with esc
public class PauseMenuManager : MonoBehaviour
{
    [SerializeField] GameObject pauseMenuUI;
    private PlayerMovement player;
    private bool isPaused = false;
    // used to hide dialoguebox if paused
    public static event System.Action<bool> PauseChanged;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
        else
            Debug.LogError("PauseMenu not assigned!");
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        player.StopMovement();
        PauseChanged?.Invoke(true);
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        PauseChanged?.Invoke(false);
    }

    // called by menu buttons
    public void QuittoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
        // also works in editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}