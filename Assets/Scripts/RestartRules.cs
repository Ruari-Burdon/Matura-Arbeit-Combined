using UnityEngine;

public interface IRestartPointStrategy
{
    int GetRestartScene(int deathScene);
}

public class RestartFromFirstLevel : IRestartPointStrategy
{
    readonly int firstLevelScene;

    public RestartFromFirstLevel(int firstLevelScene)
    {
        this.firstLevelScene = firstLevelScene;
    }

    public int GetRestartScene(int deathScene) => firstLevelScene;
}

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
    const int FirstLevelScene = 2;
    const int LastLevelScene = 11;
    static readonly int[] CheckpointScenes = { 5, 8 };

    public static IRestartPointStrategy Current { get; set; } =
        new RestartFromCheckpoint(FirstLevelScene, LastLevelScene, CheckpointScenes);
}