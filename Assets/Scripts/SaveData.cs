using System.Collections.Generic;
using UnityEngine;

// saved state of enemies (identified by ID)
[System.Serializable]
public class EnemyData
{
    public string id;
    public int health;
    public bool isAlive;
}

// stuff saved for current level
[System.Serializable]
public class SaveData
{
    public Vector2 playerPosition;
    public int playerHealth;
    public int sceneIndex;
    public int lives;
    public bool rewardTaken;
    public List<EnemyData> enemies = new List<EnemyData>();
}

// levels completed and upgrades picked
[System.Serializable]
public class ProgressData
{
    public List<string> upgrades = new List<string>();
    public List<int> clearedLevels = new List<int>();
}
