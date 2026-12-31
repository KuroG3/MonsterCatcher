using UnityEngine;

public class MainCharacterData : CharacterData
{
    public static MainCharacterData Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (team == null)
            team = GetComponentInChildren<Team>(true);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
