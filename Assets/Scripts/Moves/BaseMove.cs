using UnityEngine;
using UnityEngine.Serialization;



[CreateAssetMenu(fileName = "New Move", menuName = "Battle/Move")]
public class BaseMove : ScriptableObject
{
    public string moveName;
    public string moveDescription;
    public int basePower;
    public int manaCost;
    public int movePriority;
    public float accuracy = 1;
    public Element element;
    public MoveCategory category;
    public MoveTarget target = MoveTarget.ChosenEnemy;

    [Header("Secondary Effects")]
    public MoveSecondaryEffects secondaryEffects;
    public float secondaryEffectChance;
    [FormerlySerializedAs("statusEffect")]
    public StatusEffects statusesToApply;
    public int statusAmount = 1; //Default value is 1, but can be changed in the inspector for moves that change more than 1 stat stage.
    [FormerlySerializedAs("statToChange")]
    public BattlerStats statsToChange;
    public int statChangeAmount = 1; //Default value is 1, but can be changed in the inspector for moves that change more than 1 stat stage.
    public MoveFlags moveFlags;
}
