using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NPCDialogue : MonoBehaviour
{
    [SerializeField] string speakerName = "Name";
    [SerializeField, TextArea(2, 5)] string[] lines;
    [SerializeField] bool onlyOnce = true;

    public event System.Action Finished;

    DialogueBox dialogueBox;
    bool hasTalked = false;

    void Start()
    {
        dialogueBox = FindFirstObjectByType<DialogueBox>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (onlyOnce && hasTalked) return;
        if (dialogueBox == null || dialogueBox.IsOpen) return;

        hasTalked = true;
        dialogueBox.Show(speakerName, lines, OnDialogueFinished);
    }

    void OnDialogueFinished()
    {
        Finished?.Invoke();
    }
}