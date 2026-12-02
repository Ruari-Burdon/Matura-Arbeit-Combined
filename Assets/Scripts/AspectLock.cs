using UnityEngine;

// forces 16:9 on every screen (black bars on 16:10 or ultrawide)
public static class AspectLock
{
    const float TargetAspect = 16f / 9f;

    // runs automatically once at game start (only in builds, not in the editor)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply()
    {
#if !UNITY_EDITOR
        int screenWidth = Display.main.systemWidth;
        int screenHeight = Display.main.systemHeight;

        // taller than 16:9 (e.g. 16:10): full width, bars top and bottom
        int width = screenWidth;
        int height = Mathf.RoundToInt(width / TargetAspect);

        // wider than 16:9 (e.g. ultrawide): full height, bars left and right
        if (height > screenHeight)
        {
            height = screenHeight;
            width = Mathf.RoundToInt(height * TargetAspect);
        }

        // borderless fullscreen scales the picture and adds the black bars itself
        Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
#endif
    }
}
