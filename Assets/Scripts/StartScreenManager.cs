using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreenManager : MonoBehaviour
{
    public void StartGame()
    {
        StartNewRun();
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public static void StartNewRun()
    {
        PlayerHealth.ResetCarriedHealth();
        SaveSystem saveSystem = FindFirstObjectByType<SaveSystem>();
        if (saveSystem != null) saveSystem.ResetProgress();
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.ResetUpgrades();
        SceneManager.LoadScene(1);
    }
}