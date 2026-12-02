using UnityEngine;
using UnityEngine.UI;
// slide healthbar with VFX jump without it
public class HealthBar : MonoBehaviour, IVFXToggleEffect
{
    public Slider slider;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] float slideSpeed = 60f;

    float targetHealth;
    bool smooth = true;

    void Start()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth == null) return;

        playerHealth.HealthChanged += OnHealthChanged;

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

        // VFX decides slide or jump
        VFX.SetActive(this, true);

        if (smooth)
            slider.value = Mathf.MoveTowards(slider.value, targetHealth, slideSpeed * Time.unscaledDeltaTime);
        else
            slider.value = targetHealth;
    }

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