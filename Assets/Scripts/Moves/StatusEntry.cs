using UnityEngine;

public class StatusEntry
{
    public StatusEffect statusEffect;
    public int amount;

    public void ApplyStatus(BattlerSlot slot)
    {
        // Adds an StatusEntry to the statusApplied array of the BattlerSlot if the statusEffect is not already present, otherwise it increases the amount of the existing StatusEntry.

        if (slot.statusApplied == null)
        {
            slot.statusApplied = new StatusEffect[1];
            slot.statusApplied[0] = statusEffect;
        }
        else
        {
            for (int i = 0; i < slot.statusApplied.Length; i++)
            {
                if (slot.statusApplied[i] == statusEffect)
                {
                    // Status already applied, increase amount
                    amount++;
                    return;
                }
            }
            // Status not found, add new entry
            StatusEffect[] newStatusArray = new StatusEffect[slot.statusApplied.Length + 1];
            for (int i = 0; i < slot.statusApplied.Length; i++)
            {
                newStatusArray[i] = slot.statusApplied[i];
            }
            newStatusArray[newStatusArray.Length - 1] = statusEffect;
            slot.statusApplied = newStatusArray;
        }
    }
}

