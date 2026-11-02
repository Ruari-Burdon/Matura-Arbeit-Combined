using UnityEngine;

// Observer: hides the HUD while the upgrade choice screen is open
[RequireComponent(typeof(CanvasGroup))]
public class HudVisibility : MonoBehaviour
{
    [SerializeField] UpgradeChoiceUI upgradeChoice;

    CanvasGroup group;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        if (upgradeChoice != null) upgradeChoice.VisibilityChanged += HandleVisibilityChanged;
    }

    void OnDisable()
    {
        if (upgradeChoice != null) upgradeChoice.VisibilityChanged -= HandleVisibilityChanged;
    }

    void HandleVisibilityChanged(bool choiceOpen)
    {
        group.alpha = choiceOpen ? 0f : 1f;
    }
}