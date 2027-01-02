using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public MonsterBase characterBase;
    public string nickname;
    public int level;
    public BaseMove[] moves = new BaseMove[4];

    [Header("Effective Statistics")]
    [SerializeField] internal int eMaxHealth;
    internal int eActualHealth;
    [SerializeField] internal int eAttack;
    [SerializeField] internal int eDefense;
    [SerializeField] internal int eSpeed;
    [SerializeField] internal int eMagic;
    [SerializeField] internal int eMaxMana;
    internal int eActualMana;


    [Header("Training Points")]
    [Range(0, 64)]
    [SerializeField] internal int tpHealth;
    [Range(0, 64)]
    [SerializeField] internal int tpAttack;
    [Range(0, 64)]
    [SerializeField] internal int tpDefense;
    [Range(0, 64)]
    [SerializeField] internal int tpSpeed;
    [Range(0, 64)]
    [SerializeField] internal int tpMagic;
    [Range(0, 64)]
    [SerializeField] internal int tpMana;
    private int totalTP => tpHealth + tpAttack + tpDefense + tpSpeed + tpMagic + tpMana;


    public void SetStats()
    {
        if (characterBase == null)
        {
            return;
        }

        eMaxHealth = UpdateEffectiveStat(characterBase.health, tpHealth, level, level + 10);
        eMaxMana = UpdateEffectiveStat(characterBase.mana, tpMana, level, level + 10);
        eActualHealth = eMaxHealth;
        eActualMana = eMaxMana;

        eAttack = UpdateEffectiveStat(characterBase.attack, tpAttack, level, 5);
        eDefense = UpdateEffectiveStat(characterBase.defense, tpDefense, level, 5);
        eSpeed = UpdateEffectiveStat(characterBase.speed, tpSpeed, level, 5);
        eMagic = UpdateEffectiveStat(characterBase.magic, tpMagic, level, 5);
    }
    public void SetStartingMoveset()
    {
        UpdateMovesetForCurrentLevel();
    }

    public void UpdateMovesetForCurrentLevel()
    {
        if (moves == null || moves.Length != 4)
            moves = new BaseMove[4];
        else
        {
            for (int i = 0; i < moves.Length; i++)
                moves[i] = null;
        }

        if (characterBase == null || characterBase.movepool == null || characterBase.movepool.Length == 0)
            return;

        MovepoolEntry[] movepool = characterBase.movepool;
        if (movepool[0] != null)
            moves[0] = movepool[0].move;

        // Gather moves in learning order, excluding index 0 because it is always kept separately.
        List<BaseMove> eligibleMoves = new List<BaseMove>();
        for (int learnedLevel = 0; learnedLevel <= level; learnedLevel++)
            eligibleMoves.AddRange(GetMovesLearnedAtLevel(learnedLevel));

        int selectedMoveCount = Mathf.Min(3, eligibleMoves.Count);
        int firstSelectedIndex = eligibleMoves.Count - selectedMoveCount;
        for (int i = 0; i < selectedMoveCount; i++)
            moves[i + 1] = eligibleMoves[firstSelectedIndex + i];
    }

    public List<BaseMove> GetMovesLearnedAtLevel(int targetLevel)
    {
        List<BaseMove> movesLearnedAtLevel = new List<BaseMove>();
        if (characterBase == null || characterBase.movepool == null)
            return movesLearnedAtLevel;

        MovepoolEntry[] movepool = characterBase.movepool;
        for (int i = 1; i < movepool.Length; i++)
        {
            MovepoolEntry entry = movepool[i];
            if (entry != null && entry.move != null && entry.learningLevel == targetLevel)
                movesLearnedAtLevel.Add(entry.move);
        }

        return movesLearnedAtLevel;
    }
    private int UpdateEffectiveStat(int baseStat, int trainingPoints, int level, int growthVariant)
    {
        return ((2 * baseStat + trainingPoints) * level / 100) + growthVariant;
    }

    public int TPChange(int stat, int change, int maxTP = 64, int maxTotalTP = 150)
    {
        int availableTP = maxTotalTP - totalTP;
        int maxAllowedChange = maxTP - stat;

        change = Mathf.Clamp(change, -stat, Mathf.Min(maxAllowedChange, availableTP));

        return change;
    }
    public string TypeToText()
    {
        return characterBase.type1.ToString() + (characterBase.type2 != Element.None ? " / " + characterBase.type2.ToString() : "");
    }
}
