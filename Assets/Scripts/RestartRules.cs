using UnityEngine;
// where the player respawns
public interface IRestartPointStrategy
{
    int GetRestartScene(int deathScene);
}

public class RestartFromFirstLevel : IRestartPointStrategy  // back to lv 1
{
    readonly int firstLevelScene;

    public RestartFromFirstLevel(int firstLevelScene)
    {
        this.firstLevelScene = firstLevelScene;
    }

    public int GetRestartScene(int deathScene) => firstLevelScene;
}

// back to the last checkpoint
public class RestartFromCheckpoint : IRestartPointStrategy
{
    readonly int firstLevelScene;
    readonly int lastLevelScene;
    readonly int[] checkpointScenes;

    public RestartFromCheckpoint(int firstLevelScene, int lastLevelScene, int[] checkpointScenes)
    {
        this.firstLevelScene = firstLevelScene;
        this.lastLevelScene = lastLevelScene;
        this.checkpointScenes = checkpointScenes;
    }

    public int GetRestartScene(int deathScene)
    {
        // Emergency edge case to prevent crash if player dies before lv 1 or after last lv (theoretically impossible)
        if (deathScene < firstLevelScene || deathScene > lastLevelScene) return firstLevelScene;

        int restartScene = firstLevelScene;
        foreach (int checkpoint in checkpointScenes)
        {
            if (checkpoint <= deathScene && checkpoint > restartScene) restartScene = checkpoint;
        }
        return restartScene;
    }
}

public static class RestartRules
{
    // set scene numbers of checkpoints (4 and 7)
    static readonly int[] CheckpointScenes = { 5, 8 };

    // set restart rule
    public static IRestartPointStrategy Current { get; set; } =
        new RestartFromCheckpoint(Levels.First, Levels.Last, CheckpointScenes);
}