using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
// shows ending sequence then back to menu
public class EndingSequence : MonoBehaviour
{
    [SerializeField] CanvasGroup titleGroup;
    [SerializeField] TMP_Text pageText;
    [SerializeField] CanvasGroup hintGroup;
    [SerializeField] CreditsRoll credits;
    [SerializeField, TextArea(3, 6)] string[] pages;

    [SerializeField] float startDelay = 1f;
    [SerializeField] float titleFadeTime = 1.5f;
    [SerializeField] float hintDelay = 1f;
    [SerializeField] bool returnToMenuAtEnd = true;

    void Awake()
    {
        titleGroup.alpha = 0f;
        pageText.text = "";
        if (hintGroup != null) hintGroup.alpha = 0f;
    }

    void Start()
    {
        // stops game being paused or slow
        Time.timeScale = 1f;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        yield return new WaitForSeconds(startDelay);

        yield return StartCoroutine(Fade(titleGroup, 0f, 1f, titleFadeTime));
        yield return StartCoroutine(WaitForContinue());
        yield return StartCoroutine(Fade(titleGroup, 1f, 0f, titleFadeTime));

        foreach (string page in pages)
        {
            pageText.text = page;
            yield return StartCoroutine(WaitForContinue());
        }
        pageText.text = "";
        if (credits != null)
        {
            credits.Finished += ReturnToMenu;
            credits.Play();
        }
        else
        {
            ReturnToMenu();
        }
    }

    IEnumerator WaitForContinue()
    {
        // stop doubleclick skip whole page
        yield return null;

        float shownAt = Time.time;
        while (!ContinuePressed())
        {
            if (hintGroup != null) hintGroup.alpha = Time.time - shownAt >= hintDelay ? 1f : 0f;
            yield return null;
        }
        if (hintGroup != null) hintGroup.alpha = 0f;
    }

    bool ContinuePressed()
    {
        bool key = Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame);
        bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        return key || click;
    }

    IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }

    void ReturnToMenu()
    {
        if (returnToMenuAtEnd) SceneManager.LoadScene(0);
    }

    void OnDisable()
    {
        if (credits != null) credits.Finished -= ReturnToMenu;
    }
}