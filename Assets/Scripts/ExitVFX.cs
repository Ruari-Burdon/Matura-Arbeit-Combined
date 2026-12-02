using UnityEngine;

// portal VFX on exit open
[RequireComponent(typeof(LevelExit))]
public class ExitVFX : MonoBehaviour
{
    [SerializeField] ParticleToggle portalParticles;
    [SerializeField] ParticleSystem openBurst;

    LevelExit exit;

    void Awake()
    {
        exit = GetComponent<LevelExit>();
    }

    void OnEnable()
    {
        exit.Opened += HandleOpened;
    }

    void OnDisable()
    {
        exit.Opened -= HandleOpened;
    }

    void HandleOpened()
    {
        VFX.Spawn(openBurst, transform.position);
        VFX.SetActive(portalParticles, true);
    }
}