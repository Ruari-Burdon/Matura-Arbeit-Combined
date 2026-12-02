using UnityEngine;

// start dialogue when close to NPC
[RequireComponent(typeof(Collider2D))]
public class NPCDialogue : MonoBehaviour
{
    [SerializeField] string speakerName = "Name";
    [SerializeField, TextArea(2, 5)] string[] lines;
    [SerializeField] bool onlyOnce = true;

    // used to start tutorial when NPC done talking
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