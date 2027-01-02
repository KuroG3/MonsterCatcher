using TMPro;
using UnityEngine;

public class MainCharacterData : CharacterData
{
    public static MainCharacterData Instance { get; private set; }
    public GameObject dialogueCanvas;
    public TextMeshProUGUI dialogueName, dialogue;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSingleton()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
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

    public void ReproduceDialogue(string name, string text)
    {
        dialogueCanvas.SetActive(true);

        dialogueName.text = name;
        dialogue.text = text;
    }
}
