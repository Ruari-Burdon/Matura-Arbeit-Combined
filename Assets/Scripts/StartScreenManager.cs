using UnityEngine;
using UnityEngine.SceneManagement;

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