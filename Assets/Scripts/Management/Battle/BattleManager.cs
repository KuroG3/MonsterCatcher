using UnityEngine;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [Header("Battle Information")]
    [SerializeField] private BattlerSlot battlerSlotsAlly1;
    [SerializeField] private BattlerSlot battlerSlotsRival1;
    [SerializeField] private BattlerSlot battlerSlotsAlly2;
    [SerializeField] private BattlerSlot battlerSlotsRival2;
    [SerializeField] private TypeChart typeChart;

    [Header("Battle Flow Settings")]
    public int[] turnOrder;

    public CharacterData RivalCharacter { get; private set; }
    public Team PlayerTeam { get; private set; }
    public Team RivalTeam => RivalCharacter != null ? RivalCharacter.team : null;

    public float GetMoveEffectiveness(BaseMove move, Monster defender)
    {
        if (move == null || defender == null || defender.characterBase == null || typeChart == null)
            return 1f;

        return typeChart.GetEffectiveness(move.element, defender.characterBase.type1, defender.characterBase.type2);
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayerTeam = MainCharacterData.Instance != null ? MainCharacterData.Instance.team : null;
        RivalCharacter = CharacterData.TakeBattleRival();

        if (PlayerTeam == null)
        {
            Debug.LogError("BattleManager could not find the player's Team in MainCharacterData.", this);
            return;
        }

        if (RivalCharacter == null || RivalCharacter.team == null)
        {
            Debug.LogError("BattleManager did not receive a rival CharacterData with a Team.", this);
            return;
        }

        AssignTeamBattlers(PlayerTeam, battlerSlotsAlly1, battlerSlotsAlly2, "player");
        AssignTeamBattlers(RivalCharacter.team, battlerSlotsRival1, battlerSlotsRival2, "rival");
    }

    private void AssignTeamBattlers(Team team, BattlerSlot firstSlot, BattlerSlot secondSlot, string teamLabel)
    {
        if (firstSlot == null || secondSlot == null)
        {
            Debug.LogError($"BattleManager is missing battler slots for the {teamLabel} team.", this);
            return;
        }

        team.Initialize();

        Monster first = null;
        Monster second = null;
        Monster[] members = team.teamMembers;

        if (members != null)
        {
            foreach (Monster member in members)
            {
                if (member == null || member.eActualHealth <= 0)
                    continue;

                if (first == null)
                    first = member;
                else
                {
                    second = member;
                    break;
                }
            }
        }

        firstSlot.SetMonster(first);
        secondSlot.SetMonster(second);

        if (first == null)
            Debug.LogWarning($"The {teamLabel} team has no living monsters to assign.", this);
    }

    public void SetTurnOrder()
    {
        List<BattlerSlot> activeSlots = new List<BattlerSlot>(4);
        AddActiveSlot(activeSlots, battlerSlotsAlly1);
        AddActiveSlot(activeSlots, battlerSlotsAlly2);
        AddActiveSlot(activeSlots, battlerSlotsRival1);
        AddActiveSlot(activeSlots, battlerSlotsRival2);

        // Sort by effective speed; tie groups are randomized afterward with Fisher-Yates.
        activeSlots.Sort((slotA, slotB) => slotB.GetEffectiveStat(BattlerStat.Speed).CompareTo(slotA.GetEffectiveStat(BattlerStat.Speed)));

        int groupStart = 0;
        while (groupStart < activeSlots.Count)
        {
            int groupEnd = groupStart + 1;
            float speed = activeSlots[groupStart].GetEffectiveStat(BattlerStat.Speed);
            while (groupEnd < activeSlots.Count && activeSlots[groupEnd].GetEffectiveStat(BattlerStat.Speed) == speed)
                groupEnd++;

            for (int i = groupEnd - 1; i > groupStart; i--)
            {
                int j = Random.Range(groupStart, i + 1);
                (activeSlots[i], activeSlots[j]) = (activeSlots[j], activeSlots[i]);
            }

            groupStart = groupEnd;
        }

        turnOrder = new int[activeSlots.Count];
        for (int i = 0; i < activeSlots.Count; i++)
            turnOrder[i] = activeSlots[i].slotIndex;
    }

    private static void AddActiveSlot(List<BattlerSlot> activeSlots, BattlerSlot slot)
    {
        if (slot != null && slot.monster != null && !slot.hasMovedThisTurn)
            activeSlots.Add(slot);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
