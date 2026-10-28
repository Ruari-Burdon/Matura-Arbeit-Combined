using UnityEngine;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    [SerializeField] LevelExit exit;
    [SerializeField] UpgradeChoiceUI upgradeChoice;
    Enemy[] enemies;
    bool levelCleared = false;

    void Start()
    {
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
        if (RewardTaken) { OpenExit(); return; }
        StartCoroutine(WaitForShowingCards());

    }

    IEnumerator WaitForShowingCards()
    {
        yield return new WaitForSeconds(3f);
        if (upgradeChoice != null) upgradeChoice.Show(this);
        else OpenExit();
    }

    public void OpenExit()
    {
        if (exit != null) exit.Open();
        RewardTaken = true;
    }
    public bool RewardTaken { get; private set; }

    public void MarkRewardTaken() { RewardTaken = true; }
}
