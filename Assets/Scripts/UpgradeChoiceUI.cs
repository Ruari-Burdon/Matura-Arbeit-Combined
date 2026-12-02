using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// shows randomised cards game is paused till one picked
public class UpgradeChoiceUI : MonoBehaviour
{
    [SerializeField] UpgradeData[] upgradePool;
    [SerializeField] UpgradeCard[] cards;
    [SerializeField] float inputDelay = 1f;
    [SerializeField] float continuationWeight = 3f;

    System.Action onChosen;
    public event System.Action<bool> VisibilityChanged;

    public void Show(System.Action whenChosen)
    {
        onChosen = whenChosen;

        List<UpgradeData> options = new List<UpgradeData>();
        foreach (UpgradeData u in upgradePool)
        {
            if (IsAvailable(u)) options.Add(u);
        }

        // if all upgrades are picked, skip the screen (prevent softlock)
        if (options.Count == 0)
        {
            onChosen?.Invoke();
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
        // game paused till upgrade chosen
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
        onChosen?.Invoke();
    }

    bool IsAvailable(UpgradeData u)
    {
        UpgradeManager manager = UpgradeManager.Instance;
        // upgrade not owned and prerequisites unlocked
        if (manager == null) return u.requires == null;
        if (manager.HasUpgrade(u)) return false;
        if (u.requires != null && !manager.HasUpgrade(u.requires)) return false;
        return true;
    }

    float Weight(UpgradeData u)
    {
        // follow up upgrades slightly more likely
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

    // short delay prevent misclicks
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