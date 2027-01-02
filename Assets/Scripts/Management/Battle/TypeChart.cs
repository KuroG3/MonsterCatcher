using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ElementTypeChart
{
    public Element element;
    public List<Element> weaknesses = new List<Element>();
    public List<Element> resistances = new List<Element>();
}

[CreateAssetMenu(fileName = "Type Chart", menuName = "Battle/Type Chart")]
public class TypeChart : ScriptableObject
{
    [SerializeField] private List<ElementTypeChart> types = new List<ElementTypeChart>();

    public float GetMultiplier(Element attackingType, Element defendingType)
    {
        if (attackingType == Element.None || defendingType == Element.None)
            return 1f;

        foreach (ElementTypeChart type in types)
        {
            if (type.element != defendingType)
                continue;

            if (type.weaknesses.Contains(attackingType))
                return 2f;
            if (type.resistances.Contains(attackingType))
                return 0.5f;

            return 1f;
        }

        return 1f;
    }

    public float GetEffectiveness(Element attackingType, Element defendingType1, Element defendingType2 = Element.None)
    {
        float effectiveness = GetMultiplier(attackingType, defendingType1);
        if (defendingType2 != Element.None)
            effectiveness *= GetMultiplier(attackingType, defendingType2);

        return effectiveness;
    }
}
public enum Element
{
    None,
    Neutral,
    Fire,
    Water,
    Nature,
    Air,
    Electric,
    Earth,
    Crystal,
    Ice,
    Venom,
    Mind,
    Metalic,
    Light,
    Dark
}
