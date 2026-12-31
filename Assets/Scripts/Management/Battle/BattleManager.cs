using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [SerializeField] private BattlerSlot battlerSlotsAlly1;
    [SerializeField] private BattlerSlot battlerSlotsRival1;
    [SerializeField] private BattlerSlot battlerSlotsAlly2;
    [SerializeField] private BattlerSlot battlerSlotsRival2;

    public CharacterData RivalCharacter { get; private set; }
    public Team PlayerTeam { get; private set; }
    public Team RivalTeam => RivalCharacter != null ? RivalCharacter.team : null;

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

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
