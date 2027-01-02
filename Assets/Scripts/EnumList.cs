using UnityEngine;

public enum MoveCategory
{
    Physical,
    Special,
    Status
}

public enum BattlerStat
{
    None = 0,
    Attack = 1,
    Defense = 2,
    Speed = 3,
    Magic = 4
}

[System.Flags]
public enum BattlerStats
{
    None = 0,
    Attack = 1 << 0,
    Defense = 1 << 1,
    Speed = 1 << 2,
    Magic = 1 << 3
}

public enum StatusEffect // Represents the effective status condition applied to a monster.
{
    None,
    Poison,
    Burn,
    Static,
    Sleepy,
    Freeze,
    Dizzy,
    Enlightened,
    Cursed,
    Regeneration,
}

[System.Flags]
public enum StatusEffects // This enum is used to represent the status effects that can be applied with a move. It is a flags enum, so multiple status effects can be combined using bitwise operations.
{
    None = 0,
    Poison = 1 << 0,
    Burn = 1 << 1,
    Static = 1 << 2,
    Sleepy = 1 << 3,
    Freeze = 1 << 4,
    Dizzy = 1 << 5,
    Enlightened = 1 << 6,
    Cursed = 1 << 7,
    Regeneration = 1 << 8,
}


[System.Flags]
public enum MoveSecondaryEffects
{
    None = 0,
    CauseStatus = 1 << 0,
    StatModifier = 1 << 1,
    CausesFlinch = 1 << 2,
}
[System.Flags]
public enum MoveFlags
{
    None = 0,
    Contact = 1 << 0,
    DrainsHealth = 1 << 1,
    CausesRecoilDamage = 1 << 2,
}

public enum MoveTarget
{
    ChosenEnemy,
    Self,
    Ally,
    RandomEnemy,
    AllEnemies,
    AllAllies,
    AllBattlers
}