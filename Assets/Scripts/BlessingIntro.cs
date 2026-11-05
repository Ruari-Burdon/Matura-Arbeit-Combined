using System.Collections;
using UnityEngine;

// After a death: "The Gods Take Pity" on black, then the upgrade choice, then the restart
public class BlessingIntro : MonoBehaviour
{
    [SerializeField] CanvasGroup blackGroup;
    [SerializeField] CanvasGroup textGroup;
    [SerializeField] float textFadeTime = 1f;
    [SerializeField] float textHoldTime = 1.5f;

    void Awake()
    {
        SetAlpha(blackGroup, 0f);
        SetAlpha(textGroup, 0f);
    }

    public void Play(UpgradeChoiceUI upgradeChoice, System.Action whenChosen)
    {
        // Take over from the defeat screen's black straight away, so nothing shows through
        SetAlpha(blackGroup, 1f);
        Time.timeScale = 0f;
        StartCoroutine(Sequence(upgradeChoice, whenChosen));
    }

    IEnumerator Sequence(UpgradeChoiceUI upgradeChoice, System.Action whenChosen)
    {
        yield return StartCoroutine(Fade(textGroup, 0f, 1f, textFadeTime));
        yield return new WaitForSecondsRealtime(textHoldTime);
        yield return StartCoroutine(Fade(textGroup, 1f, 0f, textFadeTime));

        // The cards appear on the black; picking one restarts the run
        upgradeChoice.Show(whenChosen);
    }

    IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }

    void SetAlpha(CanvasGroup group, float alpha)
    {
        group.alpha = alpha;
        group.blocksRaycasts = false;
    }
}