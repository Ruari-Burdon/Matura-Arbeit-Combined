using UnityEngine;
using UnityEngine.SceneManagement;

// Start screen buttons
public class StartScreenManager : MonoBehaviour
{


    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void StartGame()
    {
        StartNewGame();
    }

    // new game clear all data and load new tutorial
    public static void StartNewGame()
    {
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.ResetUpgrades();
        SaveSystem saveSystem = FindFirstObjectByType<SaveSystem>();
        if (saveSystem != null)
        {
            saveSystem.ResetProgress();
            saveSystem.DeleteRunSave();
        }
        PlayerHealth.ResetCarriedHealth();
        SceneManager.LoadScene(1);
    }


    // on death clears run save (no save scumming) and restarts at checkpoint with upgrades kept
    public static void RestartRun()
    {
        Time.timeScale = 1f;
        int deathScene = SceneManager.GetActiveScene().buildIndex;
        SaveSystem saveSystem = FindFirstObjectByType<SaveSystem>();
        if (saveSystem != null)
        {
            saveSystem.ResetProgress();
            saveSystem.DeleteRunSave();
        }
        PlayerHealth.ResetCarriedHealth();
        SceneManager.LoadScene(RestartRules.Current.GetRestartScene(deathScene));
    }
}