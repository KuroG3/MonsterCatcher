using UnityEngine;

[CreateAssetMenu(fileName = "New Monster", menuName = "Create New Monster")]
public class MonsterBase : ScriptableObject
{
    [Header("Character Information")]
    public string characterName;
    public int characterId;
    public Element type1, type2;
    public Sprite characterSprite;
    public MovepoolEntry[] movepool;

    [Header("Base Statistics")]
    [Min(0)]
    public int health;
    public int attack;
    public int defense;
    public int speed;
    public int magic;
    public int mana;
}
