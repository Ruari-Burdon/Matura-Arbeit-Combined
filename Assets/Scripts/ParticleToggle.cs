using UnityEngine;

// looping particles on or off by VFX
[RequireComponent(typeof(ParticleSystem))]
public class ParticleToggle : MonoBehaviour, IVFXToggleEffect
{
    ParticleSystem ps;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        // off at start only on when VFX says so
        ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void SetActive(bool active)
    {
        if (active && !ps.isEmitting) ps.Play();
        else if (!active && ps.isEmitting) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

}