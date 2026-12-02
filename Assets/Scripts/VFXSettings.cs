using UnityEngine;

// On off switch for VFX
public class VFXSettings : MonoBehaviour
{
    public static VFXSettings Instance { get; private set; }
    public static bool Enabled { get; private set; } = true;

    [SerializeField] bool vfxEnabled = true;

    void Awake()
    {
        // one instance kept between scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Enabled = vfxEnabled;
    }

    // let switch changed in editor while playing (debug and testing)
    void OnValidate()
    {
        if (Instance == null || Instance == this) Enabled = vfxEnabled;
    }
}