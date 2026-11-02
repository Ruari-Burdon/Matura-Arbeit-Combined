using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour
{
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] Image iconImage;
    [SerializeField] Image cardImage;
    [SerializeField] Sprite[] raritySprites;

    UpgradeData upgrade;
    UpgradeChoiceUI choiceUI;

    public void Setup(UpgradeData data, UpgradeChoiceUI ui)
    {
        upgrade = data;
        choiceUI = ui;
        nameText.text = data.upgradeName;
        descriptionText.text = data.description;
        if (iconImage != null)
        {
            iconImage.sprite = data.icon;
            iconImage.enabled = data.icon != null;
        }
        if (cardImage != null)
        {
            cardImage.sprite = raritySprites[(int)data.rarity];
            cardImage.color = Color.white;
        }
    }

    public void OnClick()
    {
        choiceUI.Choose(upgrade);
    }
}