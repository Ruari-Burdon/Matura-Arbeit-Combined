using UnityEditor;
using UnityEngine;

// Editor tool: gives every selected object a random size
public static class RandomizeScaleTool
{
    const float MinScale = 0.7f;
    const float MaxScale = 1.2f;

    [MenuItem("Tools/Randomize Scale of Selected")]
    static void RandomizeScale()
    {
        foreach (Transform t in Selection.transforms)
        {
            Undo.RecordObject(t, "Randomize Scale");
            float size = Random.Range(MinScale, MaxScale);
            float facing = Mathf.Sign(t.localScale.x);
            t.localScale = new Vector3(size * facing, size, 1f);
        }
    }

    [MenuItem("Tools/Randomize Facing of Selected")]
    static void RandomizeFacing()
    {
        foreach (Transform t in Selection.transforms)
        {
            Undo.RecordObject(t, "Randomize Facing");
            Vector3 s = t.localScale;
            s.x = Mathf.Abs(s.x) * (Random.value < 0.5f ? -1f : 1f);
            t.localScale = s;
        }
    }
}