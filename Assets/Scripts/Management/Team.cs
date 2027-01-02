using UnityEngine;

public class Team : MonoBehaviour
{
    public Monster[] teamMembers;
    private bool initialized;

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (initialized)
            return;

        if (teamMembers != null)
        {
            foreach (Monster member in teamMembers)
            {
                if (member != null)
                {
                    member.SetStats();
                    member.SetStartingMoveset();
                }
            }
        }

        initialized = true;
    }

    public Monster GetLivingMember(Monster exception = null)
    {
        Initialize();

        if (teamMembers == null)
            return null;

        foreach (Monster member in teamMembers)
        {
            if (member != null && member.eActualHealth > 0 && member != exception)
                return member;
        }
        return null;
    }
}
