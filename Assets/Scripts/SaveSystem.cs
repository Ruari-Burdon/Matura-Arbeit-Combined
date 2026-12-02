using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// saves and loads game as JSON
public class SaveSystem : MonoBehaviour
{
    private string savePath;
    private string progressPath;
    private SaveData loadedData;
    private List<string> deadEnemies = new List<string>();

    UpgradeManager upgradeManager;
    bool isDuplicate = false;

    void Awake()
    {
        if (FindObjectsByType<SaveSystem>(FindObjectsSortMode.None).Length > 1)
        {
            isDuplicate = true;
            Destroy(gameObject);
            return;
        }
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        // save.json = current level, 
        savePath = Application.persistentDataPath + "/save.json";
        // progress.json = upgrades and cleared levels
        progressPath = Application.persistentDataPath + "/progress.json";
    }

    void Start()
    {
        if (isDuplicate) return;

        upgradeManager = UpgradeManager.Instance;
        if (upgradeManager == null) return;

        LoadProgress();
        //progress saved automatically if upgrades or levels change (crashes no longer reset)
        upgradeManager.UpgradesChanged += SaveProgress;
        upgradeManager.LevelsChanged += SaveProgress;
    }

    void OnDestroy()
    {
        if (upgradeManager != null) upgradeManager.UpgradesChanged -= SaveProgress;
        if (upgradeManager != null) upgradeManager.LevelsChanged -= SaveProgress;
    }

    void SaveProgress()
    {
        ProgressData progress = new ProgressData
        {
            upgrades = upgradeManager.GetUpgradeNames(),
            clearedLevels = upgradeManager.GetClearedLevels()
        };
        File.WriteAllText(progressPath, JsonUtility.ToJson(progress, true));
    }

    void LoadProgress()
    {
        if (!File.Exists(progressPath)) return;
        ProgressData progress = JsonUtility.FromJson<ProgressData>(File.ReadAllText(progressPath));
        upgradeManager.RestoreUpgrades(progress.upgrades);
        upgradeManager.RestoreClearedLevels(progress.clearedLevels);
    }


    public void AddDeadEnemy(string id)
    {
        if (!deadEnemies.Contains(id)) deadEnemies.Add(id);
    }

    public void Save()
    {
        WriteRunSave(SceneManager.GetActiveScene().buildIndex);
    }

    void WriteRunSave(int sceneIndex)
    {
        SaveData data = new SaveData();
        data.sceneIndex = sceneIndex;
        data.playerPosition = FindFirstObjectByType<PlayerMovement>().GetPosition();
        data.playerHealth = FindFirstObjectByType<PlayerHealth>().GetHealth();
        data.lives = FindFirstObjectByType<PlayerHealth>().GetLives();
        LevelManager level = FindFirstObjectByType<LevelManager>();
        data.rewardTaken = level != null && level.RewardTaken;

        foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            // store alive enemies
            if (deadEnemies.Contains(enemy.GetID())) continue;
            data.enemies.Add(new EnemyData { id = enemy.GetID(), health = enemy.GetHealth(), isAlive = true });
        }
        foreach (string id in deadEnemies)
        {
            // store dead enemies
            data.enemies.Add(new EnemyData { id = id, health = 0, isAlive = false });
        }

        File.WriteAllText(savePath, JsonUtility.ToJson(data, true));
    }
    // autosave every level load or quit
    void AutoSave(int sceneIndex)
    {
        if (!CanAutoSave(sceneIndex)) return;
        WriteRunSave(sceneIndex);
    }

    bool CanAutoSave(int sceneIndex)
    {
        if (isDuplicate) return false;
        // only in levels not in menus or if dead (prevent infinite upgrade glitch)
        if (!Levels.IsLevel(sceneIndex)) return false;
        if (FindFirstObjectByType<PlayerMovement>() == null) return false;
        PlayerHealth player = FindFirstObjectByType<PlayerHealth>();
        if (player == null || !player.IsAlive || player.IsReviving) return false;
        return true;
    }

    void OnApplicationQuit()
    {
        AutoSave(SceneManager.GetActiveScene().buildIndex);
    }
    public void Load()
    {
        if (!File.Exists(savePath))
        {
            return;
        }
        loadedData = JsonUtility.FromJson<SaveData>(File.ReadAllText(savePath));
        // saved data used after scene loaded
        SceneManager.LoadScene(loadedData.sceneIndex);
    }

    void OnEnable()
    {
        if (isDuplicate) return;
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
        // restore if loading save, if new level load new
        if (loadedData != null) ApplyLoadedData();
        else deadEnemies.Clear();

        AutoSave(scene.buildIndex);
    }

    void ApplyLoadedData()
    {
        // only upgrade choice if no reward picked
        if (loadedData.rewardTaken) FindFirstObjectByType<LevelManager>()?.MarkRewardTaken();

        FindFirstObjectByType<PlayerMovement>().SetPosition(loadedData.playerPosition);
        FindFirstObjectByType<PlayerHealth>().SetHealth(loadedData.playerHealth);
        FindFirstObjectByType<PlayerHealth>().SetLives(loadedData.lives);

        deadEnemies.Clear();
        foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            EnemyData saved = loadedData.enemies.Find(x => x.id == enemy.GetID());
            if (saved == null) continue;
            if (saved.isAlive && saved.health > 0) enemy.SetHealth(saved.health);
            // dead enemies spawn as corpses (no animation)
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

    public void DeleteRunSave()
    {
        if (File.Exists(savePath)) File.Delete(savePath);
    }
}