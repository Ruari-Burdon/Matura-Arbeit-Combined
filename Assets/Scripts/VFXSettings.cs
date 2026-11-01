using UnityEngine;

public class VFXSettings : MonoBehaviour
{
    public static VFXSettings Instance { get; private set; }
    public static bool Enabled { get; private set; } = true;

    [SerializeField] bool vfxEnabled = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Enabled = vfxEnabled;
    }

    void OnValidate()
    {
        if (Instance == null || Instance == this) Enabled = vfxEnabled;
    }
}