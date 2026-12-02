using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// red vignette on screen when hit or low HP
[RequireComponent(typeof(Image))]
public class DamageVignette : MonoBehaviour, IVFXEffect, IVFXToggleEffect
{
    [Header("Look")]
    [SerializeField] Color tint = new Color(0.8f, 0f, 0f, 1f);
    [SerializeField, Range(0f, 1f)] float innerRadius = 0.5f;

    [Header("Hit flash")]
    [SerializeField] float maxAlpha = 0.6f;
    [SerializeField] float fadeInTime = 0.05f;
    [SerializeField] float fadeOutTime = 0.4f;

    [Header("Low health pulse")]
    [SerializeField, Range(0f, 1f)] float lowHealthThreshold = 0.25f;
    [SerializeField] float pulseMinAlpha = 0.1f;
    [SerializeField] float pulseMaxAlpha = 0.35f;
    [SerializeField] float pulsesPerSecond = 1.2f;

    Image image;
    PlayerHealth player;
    Coroutine flashRoutine;

    float flashAlpha = 0f;
    bool isLowHealth = false;
    bool pulseActive = false;

    void Awake()
    {
        image = GetComponent<Image>();
        image.sprite = CreateVignetteSprite(128);
        image.raycastTarget = false;
        SetAlpha(0f);
    }

    void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
        if (player == null) return;

        player.Damaged += HandleDamaged;
        player.HealthChanged += HandleHealthChanged;

        HandleHealthChanged(player.currentHealth, player.TotalMaxHealth);
    }

    void OnDestroy()
    {
        if (player == null) return;
        player.Damaged -= HandleDamaged;
        player.HealthChanged -= HandleHealthChanged;
    }

    void Update()
    {
        // low health pulse disabled when no VFX
        VFX.SetActive(this, isLowHealth);

        float pulseAlpha = 0f;
        if (pulseActive)
        {
            float wave = (Mathf.Sin(Time.time * pulsesPerSecond * Mathf.PI * 2f) + 1f) * 0.5f;
            pulseAlpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha, wave);
        }

        // stops pulse and flash overlapping
        SetAlpha(Mathf.Max(flashAlpha, pulseAlpha));
    }


    void HandleDamaged()
    {
        VFX.Play(this);
    }

    void HandleHealthChanged(int current, int max)
    {
        // decides if player is low health
        isLowHealth = current > 0 && current <= max * lowHealthThreshold;
    }


    public void Play()
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        float start = flashAlpha;
        float t = 0f;
        while (t < fadeInTime)
        {
            // still works during hitstop
            t += Time.unscaledDeltaTime;
            flashAlpha = Mathf.Lerp(start, maxAlpha, t / fadeInTime);
            yield return null;
        }

        t = 0f;
        while (t < fadeOutTime)
        {
            t += Time.unscaledDeltaTime;
            flashAlpha = Mathf.Lerp(maxAlpha, 0f, t / fadeOutTime);
            yield return null;
        }

        flashAlpha = 0f;
        flashRoutine = null;
    }

    public void SetActive(bool active)
    {
        pulseActive = active;
    }


    void SetAlpha(float a)
    {
        image.color = new Color(tint.r, tint.g, tint.b, a);
    }

    // vignette image with see-through middle, solid edges (made by Claude)
    Sprite CreateVignetteSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x / (float)(size - 1) * 2f - 1f;
                float dy = y / (float)(size - 1) * 2f - 1f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy) / 1.4142f; // 0 in the centre, 1 in the corners
                float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(innerRadius, 1f, distance));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}