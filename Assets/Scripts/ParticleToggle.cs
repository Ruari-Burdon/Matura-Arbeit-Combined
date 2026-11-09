using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleToggle : MonoBehaviour, IVFXToggleEffect
{
    ParticleSystem ps;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void SetActive(bool active)
    {
        if (active && !ps.isEmitting) ps.Play();
        else if (!active && ps.isEmitting) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

}