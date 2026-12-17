using UnityEngine;

[CreateAssetMenu(filename = "NewNPCDialogue", menuName = "NPC Dialogue")]

public class NPCDialogue : MonoBehaviour
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] endDialogueLines;
    public float typingSpeed = 0.05f; 
    public AudioClip voiceSound;
    public float voicePitch = 1f;
    public bool[] autoProgressLines;
    public float autoProgressDelay = 1.5f;
                  
    public DialogueChoice[] choices;

    public Quest[] quests; 
}                      

[System.Serializable]

public class DialogueChoice
{
    public int dialogueIndex;
    public string[] choices;
    public int[] nextDialogueIndexes;
    public bool[] givesQuest;
}

public class Quest
{
    public int questInProgressIndex;
    public int questCompleted;
    public Quest quest;
}
