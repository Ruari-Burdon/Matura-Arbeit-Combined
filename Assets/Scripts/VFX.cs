using UnityEngine;

// Decides if VFX are on or Off
public interface IVFXStrategy
{
    void Spawn(ParticleSystem prefab, Vector3 position, Quaternion rotation);
    void Play(IVFXEffect effect);
    void SetActive(IVFXToggleEffect effect, bool active);
}

public class FullVFX : IVFXStrategy
{
    public void Spawn(ParticleSystem prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab != null) Object.Instantiate(prefab, position, rotation);
    }

    public void Play(IVFXEffect effect)
    {
        if (!VFX.IsMissing(effect)) effect.Play();
    }

    public void SetActive(IVFXToggleEffect effect, bool active)
    {
        if (!VFX.IsMissing(effect)) effect.SetActive(active);
    }
}

// VFX off: no VFX are spawned or played
public class NoVFX : IVFXStrategy
{
    public void Spawn(ParticleSystem prefab, Vector3 position, Quaternion rotation) { }
    public void Play(IVFXEffect effect) { }

    public void SetActive(IVFXToggleEffect effect, bool active)
    {
        if (!VFX.IsMissing(effect)) effect.SetActive(false);
    }
}

// access to all effects
public static class VFX
{
    static readonly IVFXStrategy full = new FullVFX();
    static readonly IVFXStrategy none = new NoVFX();

    static IVFXStrategy Current => VFXSettings.Enabled ? full : none;

    public static void Spawn(ParticleSystem prefab, Vector3 position) => Current.Spawn(prefab, position, Quaternion.identity);
    public static void Spawn(ParticleSystem prefab, Vector3 position, Quaternion rotation) => Current.Spawn(prefab, position, rotation);
    public static void Play(IVFXEffect effect) => Current.Play(effect);

    public static void SetActive(IVFXToggleEffect effect, bool active) => Current.SetActive(effect, active);
    // for destroyed unity objects
    public static bool IsMissing(object effect)
    {
        return effect == null || (effect is UnityEngine.Object unityObject && unityObject == null);
    }
}


// one time effects
public interface IVFXEffect
{
    void Play();
}

// looping effects
public interface IVFXToggleEffect
{
    void SetActive(bool active);
}