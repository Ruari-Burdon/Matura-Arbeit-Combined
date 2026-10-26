using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UpgradeChoiceUI : MonoBehaviour
{
    [SerializeField] UpgradeData[] upgradePool;
    [SerializeField] UpgradeCard[] cards;
    [SerializeField] float inputDelay = 1f;

    LevelManager levelManager;

    public void Show(LevelManager manager)
    {
        levelManager = manager;


        List<UpgradeData> options = new List<UpgradeData>();
        foreach (UpgradeData u in upgradePool)
        {
            if (IsAvailable(u)) options.Add(u);
        }

        foreach (UpgradeCard card in cards)
        {
            if (options.Count == 0)
            {
                card.gameObject.SetActive(false);
                continue;
            }
            int index = Random.Range(0, options.Count);
            card.gameObject.SetActive(true);
            card.Setup(options[index], this);
            options.RemoveAt(index);
        }
        
        gameObject.SetActive(true);
        Time.timeScale = 0f;
        FindFirstObjectByType<PlayerMovement>()?.StopMovement();
    }


    public void Choose(UpgradeData upgrade)
    {
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.AddUpgrade(upgrade);
        gameObject.SetActive(false);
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
}