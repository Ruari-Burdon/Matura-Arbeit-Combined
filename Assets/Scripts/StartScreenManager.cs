using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreenManager : MonoBehaviour
{
    public void StartGame()
    {
        StartNewRun();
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