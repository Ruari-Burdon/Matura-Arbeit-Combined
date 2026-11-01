using System.Collections;
using UnityEngine;

// Observer: listens to Enemy.AnyHit
// Strategy: plays through VFX, so there's no hit stop when VFX are off
public class HitStop : MonoBehaviour, IVFXEffect
{
    [SerializeField] float hitDuration = 0.04f;
    [SerializeField] float critDuration = 0.09f;
    [SerializeField] float slowTimeScale = 0.05f;

    float nextDuration;
    Coroutine routine;

    void OnEnable()
    {
        Enemy.AnyHit += HandleEnemyHit;
    }

    void OnDisable()
    {
        Enemy.AnyHit -= HandleEnemyHit;
        RestoreTime();
    }

    void HandleEnemyHit(EnemyHitInfo info)
    {
        if (info.fromThorns) return;
        nextDuration = info.isCrit ? critDuration : hitDuration;
        VFX.Play(this);
    }

    public void Play()
    {
        if (Time.timeScale == 0f) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Stop());
    }

    IEnumerator Stop()
    {
        Time.timeScale = slowTimeScale;
        yield return new WaitForSecondsRealtime(nextDuration);
        RestoreTime();
        routine = null;
    }

    void RestoreTime()
    {
        if (Mathf.Approximately(Time.timeScale, slowTimeScale)) Time.timeScale = 1f;
    }
}