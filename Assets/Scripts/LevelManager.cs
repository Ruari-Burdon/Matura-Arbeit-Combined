using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] LevelExit exit;
    [SerializeField] UpgradeChoiceUI upgradeChoice;

    Enemy[] enemies;
    DialogueBox dialogueBox;
    bool levelCleared = false;

    void Start()
    {
        dialogueBox = FindFirstObjectByType<DialogueBox>();
        enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        if (enemies.Length == 0) levelCleared = true;

        Enemy.AnyEnemyDied += OnEnemyDied;
        CheckLevelCleared();
    }

    void OnDestroy()
    {
        Enemy.AnyEnemyDied -= OnEnemyDied;
    }

    void OnEnemyDied(Enemy enemy)
    {
        CheckLevelCleared();
    }

    void CheckLevelCleared()
    {
        if (levelCleared) return;

        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsAlive) return;
        }

        levelCleared = true;
        OnLevelCleared();
    }

    void OnLevelCleared()
    {
        Debug.Log("Level cleared");
        int level = SceneManager.GetActiveScene().buildIndex;
        UpgradeManager upgrades = UpgradeManager.Instance;
        if (RewardTaken || (upgrades != null && upgrades.IsLevelCleared(level)))
        {
            OpenExit();
            return;
        }
        StartCoroutine(WaitForShowingCards());

    }

    IEnumerator WaitForShowingCards()
    {
        yield return new WaitForSeconds(3f);
        while (dialogueBox != null && dialogueBox.IsOpen) yield return null;

        if (upgradeChoice != null) upgradeChoice.Show(OpenExit);
        else OpenExit();
    }

    public void OpenExit()
    {
        Debug.Log("OpenExit, exit = " + (exit != null ? exit.name : "NONE"));
        if (exit != null) exit.Open();
        RewardTaken = true;
        if (UpgradeManager.Instance != null)
        UpgradeManager.Instance.MarkLevelCleared(SceneManager.GetActiveScene().buildIndex);
    }
    public bool RewardTaken { get; private set; }

    public void MarkRewardTaken() { RewardTaken = true; }
}
