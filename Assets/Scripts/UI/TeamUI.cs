using TMPro;
using UnityEngine;
public class TeamUI : MonoBehaviour
{
    public GameObject canvaInfo;
    public TextMeshProUGUI charName, level, typing, HP, mana, attack, defense, magic, speed;
    Team team;

    private void OnEnable()
    {
        team = MainCharacterData.Instance.team;
        foreach (Monster monster in team.teamMembers)
        {
            if (monster == null || monster.characterBase == null)
                continue;

            TMP_Text slotName = monster.GetComponentInChildren<TMP_Text>(true);
            if (slotName != null)
                slotName.text = monster.characterBase.characterName;
        }

        if (canvaInfo != null)
            canvaInfo.SetActive(false);
    }
    public void ShowSlot(Monster monster)
    {
        canvaInfo.SetActive(true);

        if (monster.nickname != "" && monster.nickname != null)
            charName.text = monster.nickname + " (" + monster.characterBase.characterName + ")";
        else
            charName.text = monster.characterBase.characterName;

        level.text = "Level " + monster.level.ToString();
        typing.text = monster.characterBase.type1.ToString();
        HP.text = $"{monster.eActualHealth}/{monster.eMaxHealth}";
        mana.text = $"{monster.eActualMana}/{monster.eMaxMana}";
        attack.text = monster.eAttack.ToString();
        defense.text = monster.eDefense.ToString();
        magic.text = monster.eMagic.ToString();
        speed.text = monster.eSpeed.ToString();
    }

    public void CloseTeamInfo()
    {
        if (canvaInfo != null)
            canvaInfo.SetActive(false);
    }

}
