using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] Sprite closedSprite;
    [SerializeField] Sprite openSprite;
    [SerializeField] float loadDelay = 0.5f;

    SpriteRenderer sr;
    bool isOpen = false;
    bool isLeaving = false;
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
        if (player != null) player.CarryHealthOver();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}