using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyData
{
    public string id;
    public int health;
    public bool isAlive;
}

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

[System.Serializable]
public class ProgressData
{
    public List<string> upgrades = new List<string>();
    public List<int> clearedLevels = new List<int>();
}
