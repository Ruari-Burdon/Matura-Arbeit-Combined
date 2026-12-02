using UnityEngine;
using UnityEngine.InputSystem;

// Debug (testing only) keys 1-4 give predefined free upgrades
public class UpgradeDebug : MonoBehaviour
{
    [SerializeField] UpgradeData[] testUpgrades;

    Key[] keys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

    void Update()
    {
        if (!Application.isEditor) return;
        if (UpgradeManager.Instance == null) return;

        for (int i = 0; i < testUpgrades.Length && i < keys.Length; i++)
        {
            if (Keyboard.current[keys[i]].wasPressedThisFrame)
                UpgradeManager.Instance.AddUpgrade(testUpgrades[i]);
        }
    }
}