using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystem : MonoBehaviour
{
    private string savePath;
    private SaveData loadedData;
    private List<string> deadEnemies = new List<string>();

    void Awake()
    {
        if (FindObjectsByType<SaveSystem>(FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        savePath = Application.persistentDataPath + "/save.json";
    }

    public void AddDeadEnemy(string id)
    {
        if (!deadEnemies.Contains(id)) deadEnemies.Add(id);
    }

    public void Save()
    {
        SaveData data = new SaveData();
        data.sceneIndex = SceneManager.GetActiveScene().buildIndex;
        data.playerPosition = FindFirstObjectByType<PlayerMovement>().GetPosition();
        data.playerHealth = FindFirstObjectByType<PlayerHealth>().GetHealth();
        LevelManager level = FindFirstObjectByType<LevelManager>();
        data.rewardTaken = level != null && level.RewardTaken;

        foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            if (deadEnemies.Contains(enemy.GetID())) continue;
            data.enemies.Add(new EnemyData { id = enemy.GetID(), health = enemy.GetHealth(), isAlive = true });
        }
        foreach (string id in deadEnemies)
        {
            data.enemies.Add(new EnemyData { id = id, health = 0, isAlive = false });
        }
        if (UpgradeManager.Instance != null) data.upgrades = UpgradeManager.Instance.GetUpgradeNames();

        File.WriteAllText(savePath, JsonUtility.ToJson(data, true));
        Debug.Log("Saved to " + savePath);
    }

    public void Load()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save found");
            return;
        }
        loadedData = JsonUtility.FromJson<SaveData>(File.ReadAllText(savePath));
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.RestoreUpgrades(loadedData.upgrades);
        SceneManager.LoadScene(loadedData.sceneIndex);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        Enemy.AnyEnemyDied += OnEnemyDied;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Enemy.AnyEnemyDied -= OnEnemyDied;
    }

    void OnEnemyDied(Enemy enemy)
    {
        AddDeadEnemy(enemy.GetID());
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (loadedData == null) { deadEnemies.Clear(); return; }
        if (loadedData.rewardTaken) FindFirstObjectByType<LevelManager>()?.MarkRewardTaken();

        FindFirstObjectByType<PlayerMovement>().SetPosition(loadedData.playerPosition);
        FindFirstObjectByType<PlayerHealth>().SetHealth(loadedData.playerHealth);

        deadEnemies.Clear();
        foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            EnemyData saved = loadedData.enemies.Find(x => x.id == enemy.GetID());
            if (saved == null) continue;
            if (saved.isAlive && saved.health > 0) enemy.SetHealth(saved.health);
            else enemy.Die(true);
        }
        foreach (EnemyData data in loadedData.enemies)
        {
            if (!data.isAlive) AddDeadEnemy(data.id);
        }
        loadedData = null;
    }
    public void ResetProgress()
    {
        deadEnemies.Clear();
        loadedData = null;
    }
}
