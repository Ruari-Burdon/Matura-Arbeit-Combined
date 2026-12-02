using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

// check if all enemies are dead (to open exit)
public class LevelManager : MonoBehaviour
{
    [SerializeField] LevelExit exit;
    [SerializeField] UpgradeChoiceUI upgradeChoice;

    Enemy[] enemies;
    DialogueBox dialogueBox;
    bool levelCleared = false;

    void Start()
    {
        if (exit == null) exit = FindFirstObjectByType<LevelExit>();
        dialogueBox = FindFirstObjectByType<DialogueBox>();
        enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        // edge case (lv with no enemies)
        if (enemies.Length == 0) levelCleared = true;

        // checks every time enemy dies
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
        int level = SceneManager.GetActiveScene().buildIndex;
        UpgradeManager upgrades = UpgradeManager.Instance;
        // if reward claimed due to reload open portal
        if (RewardTaken || (upgrades != null && upgrades.IsLevelCleared(level)))
        {
            OpenExit();
            return;
        }
        StartCoroutine(WaitForShowingCards());

    }

    IEnumerator WaitForShowingCards()
    {
        // check dialogue done before showing cards
        yield return new WaitForSeconds(3f);
        while (dialogueBox != null && dialogueBox.IsOpen) yield return null;

        // exit open when card is picked
        if (upgradeChoice != null) upgradeChoice.Show(OpenExit);
        else OpenExit();
    }

    public void OpenExit()
    {
        if (exit != null) exit.Open();
        RewardTaken = true;
        if (UpgradeManager.Instance != null)
        UpgradeManager.Instance.MarkLevelCleared(SceneManager.GetActiveScene().buildIndex);
    }
    public bool RewardTaken { get; private set; }

    public void MarkRewardTaken() { RewardTaken = true; }
}
