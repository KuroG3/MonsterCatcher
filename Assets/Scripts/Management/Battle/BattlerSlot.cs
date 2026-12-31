using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattlerSlot : MonoBehaviour
{
    public Monster monster;

    [Header("Slot HUD")]
    [SerializeField] private RectTransform healthBarsRoot;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private Slider hpBar;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private bool showHpPercentage;
    [SerializeField] private Slider manaBar;
    [SerializeField] private TMP_Text manaText;
    [SerializeField] private bool showManaPercentage;

    private Image hpFillImage;
    private Image manaFillImage;

    private void Awake()
    {
        ConfigureBar(hpBar, out hpFillImage);
        ConfigureBar(manaBar, out manaFillImage);
        RefreshHud();
    }

    private void Update()
    {
        RefreshHud();
    }

    public void SetMonster(Monster newMonster)
    {
        monster = newMonster;
        RefreshHud();
    }

    private void RefreshHud()
    {
        if (monster == null)
        {
            if (nameLabel != null)
                nameLabel.text = string.Empty;
            SetBarValue(hpBar, hpFillImage, 0, 0);
            if (hpText != null)
                hpText.text = "0/0";
            SetBarValue(manaBar, manaFillImage, 0, 0);
            if (manaText != null)
                manaText.text = "0/0";
            return;
        }

        if (healthBarsRoot != null && !healthBarsRoot.gameObject.activeSelf)
            healthBarsRoot.gameObject.SetActive(true);

        if (nameLabel != null)
        {
            if (!string.IsNullOrEmpty(monster.nickname))
                nameLabel.text = monster.nickname;
            else if (monster.characterBase != null)
                nameLabel.text = monster.characterBase.characterName;
            else
                nameLabel.text = monster.name;
        }

        int maxHealth = Mathf.Max(0, monster.eMaxHealth);
        int currentHealth = Mathf.Clamp(monster.eActualHealth, 0, maxHealth);
        float healthRatio = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        if (hpText != null)
            hpText.text = showHpPercentage
                ? $"{Mathf.RoundToInt(healthRatio * 100f)}%"
                : $"{currentHealth}/{maxHealth}";
        SetBarValue(hpBar, hpFillImage, currentHealth, maxHealth);

        int maxMana = Mathf.Max(0, monster.eMaxMana);
        int currentMana = Mathf.Clamp(monster.eActualMana, 0, maxMana);
        float manaRatio = maxMana > 0 ? (float)currentMana / maxMana : 0f;
        if (manaText != null)
            manaText.text = showManaPercentage
                ? $"{Mathf.RoundToInt(manaRatio * 100f)}%"
                : $"{currentMana}/{maxMana}";
        SetBarValue(manaBar, manaFillImage, currentMana, maxMana);
    }

    private static void ConfigureBar(Slider bar, out Image fillImage)
    {
        fillImage = null;
        if (bar == null)
            return;

        Image trackImage = bar.GetComponent<Image>();
        if (trackImage != null)
            trackImage.color = Color.black;

        RectTransform fillRect = bar.fillRect;
        if (fillRect == null)
            return;

        fillImage = fillRect.GetComponent<Image>();
        bar.interactable = false;
    }

    private static void SetBarValue(Slider bar, Image fillImage, int current, int maximum)
    {
        float ratio = maximum > 0 ? Mathf.Clamp01((float)current / maximum) : 0f;
        if (bar != null)
        {
            bar.minValue = 0f;
            bar.maxValue = Mathf.Max(1, maximum);
            bar.wholeNumbers = true;
            bar.value = current;
        }

        if (fillImage == null)
            return;

        fillImage.color = ratio > 0.5f
            ? Color.green
            : ratio >= 0.25f ? new Color(1f, 0.5f, 0f, 1f) : Color.red;
    }
}
