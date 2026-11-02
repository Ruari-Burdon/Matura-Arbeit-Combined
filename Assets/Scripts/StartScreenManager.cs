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
        RestartRun();
    }

    public static void RestartRun()
    {
        SaveSystem saveSystem = FindFirstObjectByType<SaveSystem>();
        if (saveSystem != null)
        {
            saveSystem.ResetProgress();
            saveSystem.DeleteRunSave();
        }
        PlayerHealth.ResetCarriedHealth();
        SceneManager.LoadScene(1);
    }
}