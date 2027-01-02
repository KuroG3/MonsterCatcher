using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterOnBattle : MonoBehaviour
{
    public CharacterData characterData;
    public string preBattleDialogue;
    public string postBattleDialogue;
    private bool battleTriggered;

    public void TriggerBattle()
    {
        if (battleTriggered)
            return;

        if (characterData == null)
        {
            Debug.LogError("TriggerBattle needs a CharacterData reference.", this);
            return;
        }

        if (characterData.team == null)
        {
            Debug.LogError($"{characterData.characterName} has no Team assigned.", characterData);
            return;
        }

        battleTriggered = true;
        CharacterData rivalCopy = Instantiate(characterData.gameObject).GetComponent<CharacterData>();
        if (rivalCopy == null || rivalCopy.team == null)
        {
            Debug.LogError("The rival copy must contain CharacterData and a Team.", this);
            if (rivalCopy != null)
                Destroy(rivalCopy.gameObject);
            return;
        }

        rivalCopy.name = characterData.name;
        EnterOnBattle copiedTrigger = rivalCopy.GetComponent<EnterOnBattle>();
        if (copiedTrigger != null)
            copiedTrigger.enabled = false;

        foreach (Renderer renderer in rivalCopy.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = false;

        DontDestroyOnLoad(rivalCopy.gameObject);
        CharacterData.SetBattleRival(rivalCopy);
        SceneManager.LoadScene("BattleScene");
    }
}
