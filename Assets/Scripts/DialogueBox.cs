using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// dialogue boxes show and stop player movement
public class DialogueBox : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text lineText;
    [SerializeField] CanvasGroup hintGroup;
    [SerializeField] float hintDelay = 1f;
    bool isPaused = false;
    float alphaBeforePause;

    PlayerInput playerInput;
    PlayerMovement playerMovement;

    public bool IsOpen { get; private set; }
    public event System.Action<bool> PlayerControlChanged;

    void Awake()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
        SetHint(false);
    }

    public void Show(string speaker, string[] lines, System.Action whenFinished)
    {
        if (IsOpen) return;
        StartCoroutine(Run(speaker, lines, whenFinished));
    }

    IEnumerator Run(string speaker, string[] lines, System.Action whenFinished)
    {
        IsOpen = true;
        SetPlayerControl(false);
        nameText.text = speaker;
        group.alpha = 1f;

        foreach (string line in lines)
        {
            lineText.text = line;
            SetHint(false);
            // stop double clicks skipping two lines by mistake
            yield return null;

            float shownAt = Time.unscaledTime;
            // hint how to continue dialogue appear after 1s
            while (!ContinuePressed())
            {
                SetHint(Time.unscaledTime - shownAt >= hintDelay);
                yield return null;
            }
        }
        SetHint(false);

        group.alpha = 0f;
        SetPlayerControl(true);
        IsOpen = false;
        whenFinished?.Invoke();
    }

    void SetPlayerControl(bool enabled)
    {
        if (playerInput == null) playerInput = FindFirstObjectByType<PlayerInput>();
        if (playerMovement == null) playerMovement = FindFirstObjectByType<PlayerMovement>();

        if (!enabled && playerMovement != null) playerMovement.StopMovement();
        if (playerInput == null) return;

        // stops player input while dialogue open
        if (enabled) playerInput.ActivateInput();
        else playerInput.DeactivateInput();
        PlayerControlChanged?.Invoke(enabled);
    }

    bool ContinuePressed()
    {
        if (isPaused) return false;
        return Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
    }
    void SetHint(bool visible)
    {
        if (hintGroup != null) hintGroup.alpha = visible ? 1f : 0f;
    }

    void OnEnable()
    {
        PauseMenuManager.PauseChanged += OnPauseChanged;
    }

    void OnDisable()
    {
        PauseMenuManager.PauseChanged -= OnPauseChanged;
    }

    // hides if game is paused and reappears after (aesthetic)
    void OnPauseChanged(bool paused)
    {
        isPaused = paused;
        if (paused)
        {
            alphaBeforePause = group.alpha;
            group.alpha = 0f;
        }
        else
        {
            group.alpha = alphaBeforePause;
        }
    }
}