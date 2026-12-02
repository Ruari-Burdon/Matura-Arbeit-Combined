using UnityEngine;
// learn to block attacks and counter attack
public class BlockPractice : MonoBehaviour
{
    // Tutorial steps
    enum PracticeState { Waiting, Blocking, Explaining, Countering, Done }

    [Header("References")]
    [SerializeField] NPCDialogue mentor;
    [SerializeField] EnemyAI trainingEnemy;
    [SerializeField] GameObject gate;

    [Header("Blocking")]
    [SerializeField] int blocksNeeded = 3;

    [Header("Countering")]
    [SerializeField] string speakerName = "Mentor";
    [SerializeField, TextArea(2, 5)] string[] counterLines;
    [SerializeField, TextArea(2, 5)] string[] congratulateLines;
    [SerializeField] int countersNeeded = 3;
    [SerializeField] float counterWindow = 1f;
    // only one counterattack per strike counts
    [SerializeField] float sameStrikeWindow = 0.3f;
    float lastCountedBlock = -100f;

    [Header("End")]
    [SerializeField] bool defeatEnemyWhenDone = true;

    PracticeState state = PracticeState.Waiting;
    PlayerHealth player;
    PlayerBlockAttack blocker;
    Enemy enemy;
    DialogueBox dialogueBox;
    int blocks = 0;
    int counters = 0;
    float lastBlockTime = -100f;
    

    void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
        dialogueBox = FindFirstObjectByType<DialogueBox>();
        if (trainingEnemy != null) enemy = trainingEnemy.GetComponent<Enemy>();

        SetEnemyActive(false);

        // wait until NPC has finished talking
        if (mentor != null) mentor.Finished += StartBlocking;
        if (player != null) player.Blocked += OnBlocked;
        if (enemy != null) enemy.Hit += OnEnemyHit;
    }

    void OnDestroy()
    {
        if (mentor != null) mentor.Finished -= StartBlocking;
        if (player != null) player.Blocked -= OnBlocked;
        if (enemy != null) enemy.Hit -= OnEnemyHit;
    }

    void StartBlocking()
    {
        if (state != PracticeState.Waiting) return;
        state = PracticeState.Blocking;
        SetEnemyActive(true);
    }

    void OnBlocked()
    {
        if (Time.time - lastCountedBlock < sameStrikeWindow) return;
        lastCountedBlock = Time.time;
        lastBlockTime = Time.time;

        if (state != PracticeState.Blocking) return;
        blocks++;
        if (blocks >= blocksNeeded) ExplainCounter();
    }

    void ExplainCounter()
    {
        state = PracticeState.Explaining;
        SetEnemyActive(false);

        if (dialogueBox != null && counterLines.Length > 0)
            dialogueBox.Show(speakerName, counterLines, StartCountering);
        else
            StartCountering();
    }

    void StartCountering()
    {
        state = PracticeState.Countering;
        lastBlockTime = -100f;
        SetEnemyActive(true);
    }

    void OnEnemyHit(EnemyHitInfo info)
    {
        if (state != PracticeState.Countering || info.fromThorns) return;
        // hit the enemy after block for a counter
        if (Time.time - lastBlockTime > counterWindow) return;

        counters++;
        lastBlockTime = -100f;
        if (counters >= countersNeeded) FinishPractice();
    }

    void FinishPractice()
    {
        state = PracticeState.Done;
        SetEnemyActive(false);
        if (gate != null) gate.SetActive(false);

        if (defeatEnemyWhenDone && enemy != null) enemy.Die();

        if (dialogueBox != null && congratulateLines.Length > 0)
            dialogueBox.Show(speakerName, congratulateLines, Congratulate);
        else
            Congratulate();
    }

    void Congratulate()
    {
        
    }

    void SetEnemyActive(bool active)
    {
        if (trainingEnemy == null) return;

        // stops enemy from attacking too early
        trainingEnemy.enabled = active;

        if (!active)
        {
            Animator anim = trainingEnemy.GetComponent<Animator>();
            if (anim != null) anim.SetBool("IsMoving", false);
        }
    }
}