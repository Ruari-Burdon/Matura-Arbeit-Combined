using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// scrolls credits allows skips
public class CreditsRoll : MonoBehaviour
{
    [SerializeField] RectTransform content;
    [SerializeField] CanvasGroup group;
    [SerializeField, Range(0f, 1f)] float startHeight = 0.5f;
    [SerializeField] float scrollSpeed = 60f;

    // Observer: EndingSequence, returns to menu when done
    public event System.Action Finished;

    RectTransform panel;

    void Awake()
    {
        panel = (RectTransform)transform;
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    public void Play()
    {
        StartCoroutine(Roll());
    }

    IEnumerator Roll()
    {
        group.alpha = 1f;
        // set textheight to correct
        Canvas.ForceUpdateCanvases(); 
        content.anchoredPosition = new Vector2(0f, panel.rect.height * startHeight);
        // done when credits scrolled to top
        float endY = panel.rect.height + content.rect.height;

        yield return null;

        while (content.anchoredPosition.y < endY)
        {
            if (SkipPressed()) break;
            content.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
            yield return null;
        }

        Finished?.Invoke();
    }

    bool SkipPressed()
    {
        bool key = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
        bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        return key || click;
    }
}