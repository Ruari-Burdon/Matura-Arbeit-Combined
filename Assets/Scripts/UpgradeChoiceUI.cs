using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeChoiceUI : MonoBehaviour
{
    [SerializeField] UpgradeData[] upgradePool;
    [SerializeField] UpgradeCard[] cards;
    [SerializeField] float inputDelay = 1f;
    [SerializeField] float continuationWeight = 3f;

    LevelManager levelManager;
    public event System.Action<bool> VisibilityChanged;

    public void Show(LevelManager manager)
    {
        levelManager = manager;

        List<UpgradeData> options = new List<UpgradeData>();
        foreach (UpgradeData u in upgradePool)
        {
            if (IsAvailable(u)) options.Add(u);
        }

        // Every upgrade already owned: skip the screen and open the exit straight away
        if (options.Count == 0)
        {
            levelManager.OpenExit();
            return;
        }

        foreach (UpgradeCard card in cards)
        {
            if (options.Count == 0)
            {
                card.gameObject.SetActive(false);
                continue;
            }
            UpgradeData pick = PickWeighted(options);
            card.gameObject.SetActive(true);
            card.Setup(pick, this);
            options.Remove(pick);
        }

        gameObject.SetActive(true);
        VisibilityChanged?.Invoke(true);
        Time.timeScale = 0f;
        FindFirstObjectByType<PlayerMovement>()?.StopMovement();
        StartCoroutine(EnableCardsAfterDelay());
    }

    public void Choose(UpgradeData upgrade)
    {
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.AddUpgrade(upgrade);
        gameObject.SetActive(false);
        VisibilityChanged?.Invoke(false);
        Time.timeScale = 1f;
        levelManager.OpenExit();
    }

    bool IsAvailable(UpgradeData u)
    {
        UpgradeManager manager = UpgradeManager.Instance;
        if (manager == null) return u.requires == null;
        if (manager.HasUpgrade(u)) return false;
        if (u.requires != null && !manager.HasUpgrade(u.requires)) return false;
        return true;
    }

    float Weight(UpgradeData u)
    {
        return u.requires != null ? continuationWeight : 1f;
    }

    UpgradeData PickWeighted(List<UpgradeData> options)
    {
        float total = 0f;
        foreach (UpgradeData u in options) total += Weight(u);

        float roll = Random.value * total;
        foreach (UpgradeData u in options)
        {
            roll -= Weight(u);
            if (roll <= 0f) return u;
        }
        return options[options.Count - 1];
    }

    IEnumerator EnableCardsAfterDelay()
    {
        SetCardsInteractable(false);
        yield return new WaitForSecondsRealtime(inputDelay);
        SetCardsInteractable(true);
    }

    void SetCardsInteractable(bool value)
    {
        foreach (UpgradeCard card in cards)
            card.GetComponent<Button>().interactable = value;
    }
}