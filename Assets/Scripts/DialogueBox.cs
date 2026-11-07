using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueBox : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text lineText;

    PlayerInput playerInput;
    PlayerMovement playerMovement;

    public bool IsOpen { get; private set; }
    public event System.Action<bool> PlayerControlChanged;

    void Awake()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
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
            yield return null;
            while (!ContinuePressed()) yield return null;
        }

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

        if (enabled) playerInput.ActivateInput();
        else playerInput.DeactivateInput();
        PlayerControlChanged?.Invoke(enabled);
    }

    bool ContinuePressed()
    {
        return Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
    }
}