using UnityEngine;

/// <summary>
/// General data shared by characters in the game.
/// </summary>
public class CharacterData : MonoBehaviour
{
    public static CharacterData BattleRival { get; private set; }

    [Header("Character Information")]
    public string characterName;
    [Header("Team")]
    public Team team;

    public static void SetBattleRival(CharacterData rival)
    {
        if (BattleRival != null && BattleRival != rival)
            Destroy(BattleRival.gameObject);

        BattleRival = rival;
    }

    public static CharacterData TakeBattleRival()
    {
        CharacterData rival = BattleRival;
        BattleRival = null;
        return rival;
    }
}
