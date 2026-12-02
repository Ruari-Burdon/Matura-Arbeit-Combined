using System.Collections;
using UnityEngine;

// defeat screen fades in then fades to blessing screen
public class DefeatScreen : MonoBehaviour
{
    [SerializeField] CanvasGroup defeatGroup;
    [SerializeField] CanvasGroup fadeGroup;
    [SerializeField] BlessingIntro blessingIntro;
    [SerializeField] UpgradeChoiceUI upgradeChoice;
    [SerializeField] float delayBeforeShow = 1f;
    [SerializeField] float fadeInTime = 0.5f;
    [SerializeField] float holdTime = 2f;
    [SerializeField] float fadeOutTime = 1f;

    bool isShowing = false;
    PlayerHealth playerHealth;

    void Awake()
    {
        Hide(defeatGroup);
        Hide(fadeGroup);
    }

    void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null) playerHealth.Died += Show;
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.Died -= Show;
    }

    void Hide(CanvasGroup group)
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    public void Show()
    {
        if (isShowing) return;
        isShowing = true;
        StartCoroutine(DefeatSequence());
    }

    IEnumerator DefeatSequence()
    {
        yield return new WaitForSeconds(delayBeforeShow);
        yield return StartCoroutine(Fade(defeatGroup, fadeInTime));
        yield return new WaitForSeconds(holdTime);
        yield return StartCoroutine(Fade(fadeGroup, fadeOutTime));

        // switch to blessing choice then restart
        if (blessingIntro != null && upgradeChoice != null)
        {
            blessingIntro.Play(upgradeChoice, StartScreenManager.RestartRun);
            Hide(fadeGroup);
            Hide(defeatGroup);
        }
        else
        {
            StartScreenManager.RestartRun();
        }
    }

    IEnumerator Fade(CanvasGroup group, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        group.alpha = 1f;
    }
}
