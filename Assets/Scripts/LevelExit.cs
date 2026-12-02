using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// portal shut until all enemies killed then load next level
public class LevelExit : MonoBehaviour
{
    [SerializeField] Sprite closedSprite;
    [SerializeField] Sprite openSprite;
    [SerializeField] float loadDelay = 0.5f;

    SpriteRenderer sr;
    bool isOpen = false;
    bool isLeaving = false;
    // used by exitVFX
    public event System.Action Opened;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (closedSprite != null) sr.sprite = closedSprite;
    }

    public void Open()
    {
        gameObject.SetActive(true);
        isOpen = true;
        if (openSprite != null) sr.sprite = openSprite;
        Opened?.Invoke();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!isOpen || isLeaving) return;
        if (!other.CompareTag("Player")) return;
        isLeaving = true;
        StartCoroutine(LoadNextLevel());
    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(loadDelay);
        PlayerHealth player = FindFirstObjectByType<PlayerHealth>();
        // health and lives the same for next level
        if (player != null) player.CarryHealthOver();
        // load next scene (set in build order)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}