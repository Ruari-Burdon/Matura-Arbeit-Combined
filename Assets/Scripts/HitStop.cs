using System.Collections;
using UnityEngine;
// freeze on hits longer for crits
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
        // thorns doesn't trigger it
        if (info.fromThorns) return;
        nextDuration = info.isCrit ? critDuration : hitDuration;
        VFX.Play(this);
    }

    public void Play()
    {
        // don't run if game paused
        if (Time.timeScale == 0f) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Stop());
    }

    IEnumerator Stop()
    {
        Time.timeScale = slowTimeScale;
        // wait realtime cause game slow
        yield return new WaitForSecondsRealtime(nextDuration);
        RestoreTime();
        routine = null;
    }

    void RestoreTime()
    {
        if (Mathf.Approximately(Time.timeScale, slowTimeScale)) Time.timeScale = 1f;
    }
}