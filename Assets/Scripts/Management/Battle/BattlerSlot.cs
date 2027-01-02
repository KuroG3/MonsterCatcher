using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattlerSlot : MonoBehaviour
{
    private static readonly float[] StatMultiplierStages = { 2f / 5f, 2f / 4f, 2f / 3f, 1f, 3f / 2f, 4f / 2f, 5f / 2f };

    public Monster monster;
    public StatusEffect[] statusApplied;
    [Header("Slot Settings")]
    public int slotIndex; //Set in the inspector to determine which slot this is.
    public bool hasMovedThisTurn { get; set; } = false;

    [Header("Stat Settings")]

    public float attackStatMultiplier = 1f;
    public float defenseStatMultiplier = 1f;
    public float speedStatMultiplier = 1f;
    public float magicStatMultiplier = 1f;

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

    public float GetEffectiveStat(BattlerStat stat)
    {
        if (monster == null)
            return 0f;

        switch (stat)
        {
            case BattlerStat.Attack:
                return monster.eAttack * attackStatMultiplier;
            case BattlerStat.Defense:
                return monster.eDefense * defenseStatMultiplier;
            case BattlerStat.Speed:
                return monster.eSpeed * speedStatMultiplier;
            case BattlerStat.Magic:
                return monster.eMagic * magicStatMultiplier;
            default:
                return 0f;
        }
    }

    public void SetStatMultiplier(BattlerStat stat, int amount)
    {
        float currentMultiplier;
        switch (stat)
        {
            case BattlerStat.Attack:
                currentMultiplier = attackStatMultiplier;
                break;
            case BattlerStat.Defense:
                currentMultiplier = defenseStatMultiplier;
                break;
            case BattlerStat.Speed:
                currentMultiplier = speedStatMultiplier;
                break;
            case BattlerStat.Magic:
                currentMultiplier = magicStatMultiplier;
                break;
            default:
                return;
        }

        int currentStage = 0;
        float closestDifference = Mathf.Abs(currentMultiplier - StatMultiplierStages[0]);
        for (int i = 1; i < StatMultiplierStages.Length; i++)
        {
            float difference = Mathf.Abs(currentMultiplier - StatMultiplierStages[i]);
            if (difference < closestDifference)
            {
                currentStage = i;
                closestDifference = difference;
            }
        }

        float newMultiplier = StatMultiplierStages[Mathf.Clamp(currentStage + amount, 0, StatMultiplierStages.Length - 1)];
        switch (stat)
        {
            case BattlerStat.Attack:
                attackStatMultiplier = newMultiplier;
                break;
            case BattlerStat.Defense:
                defenseStatMultiplier = newMultiplier;
                break;
            case BattlerStat.Speed:
                speedStatMultiplier = newMultiplier;
                break;
            case BattlerStat.Magic:
                magicStatMultiplier = newMultiplier;
                break;
        }
    }

    public void SetStatMultipliers(BattlerStats stats, int amount)
    {
        if ((stats & BattlerStats.Attack) != 0)
            SetStatMultiplier(BattlerStat.Attack, amount);
        if ((stats & BattlerStats.Defense) != 0)
            SetStatMultiplier(BattlerStat.Defense, amount);
        if ((stats & BattlerStats.Speed) != 0)
            SetStatMultiplier(BattlerStat.Speed, amount);
        if ((stats & BattlerStats.Magic) != 0)
            SetStatMultiplier(BattlerStat.Magic, amount);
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
            SetBarValue(manaBar, manaFillImage, 0, 0, new Color(0.1f, 0.45f, 1f));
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
        SetBarValue(manaBar, manaFillImage, currentMana, maxMana, new Color(0.1f, 0.45f, 1f));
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

    private static void SetBarValue(Slider bar, Image fillImage, int current, int maximum, Color? fixedColor = null)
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

        fillImage.color = fixedColor ?? (ratio > 0.5f
            ? Color.green
            : ratio >= 0.25f ? new Color(1f, 0.5f, 0f, 1f) : Color.red);
    }
}
