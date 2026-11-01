using UnityEngine;
using UnityEngine.UI;

// Observer: listens to the player's HealthChanged event
// Strategy: VFX decides whether the bar slides (VFX on) or jumps (VFX off)
public class HealthBar : MonoBehaviour, IVFXToggleEffect
{
    public Slider slider;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] float slideSpeed = 60f; // health points per second

    float targetHealth;
    bool smooth = true;

    void Start()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth == null) return;

        playerHealth.HealthChanged += OnHealthChanged;

        // Start at the right value straight away, without sliding in from zero
        slider.maxValue = playerHealth.TotalMaxHealth;
        targetHealth = playerHealth.currentHealth;
        slider.value = targetHealth;
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.HealthChanged -= OnHealthChanged;
    }

    void Update()
    {
        // Full VFX switches sliding on, no VFX switches it off; asked every frame so switching works live
        VFX.SetActive(this, true);

        if (smooth)
            slider.value = Mathf.MoveTowards(slider.value, targetHealth, slideSpeed * Time.unscaledDeltaTime);
        else
            slider.value = targetHealth;
    }

    // IVFXToggleEffect: "active" here means "slide smoothly"
    public void SetActive(bool active)
    {
        smooth = active;
    }

    void OnHealthChanged(int current, int max)
    {
        slider.maxValue = max;
        targetHealth = current;
    }

    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
    }

    public void SetHealth(int health)
    {
        targetHealth = health;
    }
}