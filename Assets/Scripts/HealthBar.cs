using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    [SerializeField] PlayerHealth playerHealth;

    void Start()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth == null) return;

        playerHealth.HealthChanged += OnHealthChanged;
        OnHealthChanged(playerHealth.currentHealth, playerHealth.TotalMaxHealth);
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.HealthChanged -= OnHealthChanged;
    }

    void OnHealthChanged(int current, int max)
    {
        SetMaxHealth(max);
        SetHealth(current);
    }

    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
        slider.value = health;
    }

    public void SetHealth(int health)
    {
        slider.value = health;
    }
}
