using UnityEngine;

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

public class NoVFX : IVFXStrategy
{
    public void Spawn(ParticleSystem prefab, Vector3 position, Quaternion rotation) { }
    public void Play(IVFXEffect effect) { }

    public void SetActive(IVFXToggleEffect effect, bool active)
    {
        if (!VFX.IsMissing(effect)) effect.SetActive(false);
    }
}

public static class VFX
{
    static readonly IVFXStrategy full = new FullVFX();
    static readonly IVFXStrategy none = new NoVFX();

    static IVFXStrategy Current => VFXSettings.Enabled ? full : none;

    public static void Spawn(ParticleSystem prefab, Vector3 position) => Current.Spawn(prefab, position, Quaternion.identity);
    public static void Spawn(ParticleSystem prefab, Vector3 position, Quaternion rotation) => Current.Spawn(prefab, position, rotation);
    public static void Play(IVFXEffect effect) => Current.Play(effect);

    public static void SetActive(IVFXToggleEffect effect, bool active) => Current.SetActive(effect, active);
    public static bool IsMissing(object effect)
    {
        return effect == null || (effect is UnityEngine.Object unityObject && unityObject == null);
    }
}


public interface IVFXEffect
{
    void Play();
}

public interface IVFXToggleEffect
{
    void SetActive(bool active);
}