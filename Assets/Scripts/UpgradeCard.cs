using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour
{
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] Image iconImage;
    [SerializeField] Image cardImage;
    [SerializeField] Color[] rarityColors =
    {
        new Color(0.85f, 0.85f, 0.85f),
        new Color(0.3f, 0.55f, 1f),     
        new Color(0.7f, 0.35f, 1f),     
        new Color(1f, 0.75f, 0.2f)      
    };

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
            cardImage.color = rarityColors[(int)data.rarity];
        }
    }

    public void OnClick()
    {
        choiceUI.Choose(upgrade);
    }
}