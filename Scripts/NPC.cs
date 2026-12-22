using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData;
    private Completed completed;
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private int questIndex;
    private bool isTyping, isDialogueActive;

    private enum QuestState { NotStarted, InProgress, Completed }
    private QuestState questState = QuestState.NotStarted;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
            return;

        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        SyncQuestState();

        dialogueIndex = 0;

        if (dialogueData.quests != null &&
            questIndex >= 0 &&
            questIndex < dialogueData.quests.Length)
        {
            QuestList selectedQuest = dialogueData.quests[questIndex];

            if (selectedQuest != null)
            {
                if (questState == QuestState.InProgress)
                {
                    dialogueIndex = selectedQuest.questInProgressIndex;
                }
                else if (questState == QuestState.Completed)
                {
                    dialogueIndex = selectedQuest.questCompletedIndex;
                }
            }
        }

        isDialogueActive = true;

        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    private void SyncQuestState()
    {
        if (dialogueData.quests == null ||
            questIndex < 0 ||
            questIndex >= dialogueData.quests.Length)
        {
            questState = QuestState.NotStarted;
            return;
        }

        QuestList questList = dialogueData.quests[questIndex];

        if (questList == null || questList.quest == null)
        {
            questState = QuestState.NotStarted;
            return;
        }

        string questID = questList.quest.questID;

        if (QuestController.Instance.IsQuestCompleted(questID) ||
            QuestController.Instance.IsQuestHandedIn(questID))
        {
            questState = QuestState.Completed;
        }
        else if (QuestController.Instance.IsQuestActive(questID))
        {
            questState = QuestState.InProgress;
        }
        else
        {
            questState = QuestState.NotStarted;
        }
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
            return;
        }

        dialogueUI.ClearChoices();

        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        foreach (DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if (dialogueChoice.dialogueIndex == dialogueIndex)
            {
                DisplayChoices(dialogueChoice);
                return;
            }

        }

        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            DisplayCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {
        for (int i = 0; i < choice.choices.Length; i++)
        {
            if (i >= choice.nextDialogueIndexes.Length)
            {
                Debug.LogError("Missing next dialogue index!");
                continue;
            }

            int nextIndex = choice.nextDialogueIndexes[i];

            bool givesQuest =
                choice.givesQuest != null &&
                i < choice.givesQuest.Length &&
                choice.givesQuest[i];

            int selectedQuestIndex =
                choice.questIndexes != null &&
                i < choice.questIndexes.Length
                ? choice.questIndexes[i]
                : -1;

            dialogueUI.CreateChoiceButton(
                choice.choices[i],
                () => ChooseOption(nextIndex, givesQuest, selectedQuestIndex)
            );
        }
    }

    void ChooseOption(int nextIndex, bool givesQuest, int selectedQuestIndex)
    {
        if (givesQuest)
        {
            if (dialogueData.quests == null ||
                selectedQuestIndex < 0 ||
                selectedQuestIndex >= dialogueData.quests.Length)
            {
                Debug.LogError($"Invalid quest index: {selectedQuestIndex}");
                return;
            }

            QuestList selectedQuest = dialogueData.quests[selectedQuestIndex];

            if (selectedQuest == null || selectedQuest.quest == null)
            {
                Debug.LogError($"No quest assigned at index {selectedQuestIndex}");
                return;
            }

            if (QuestController.Instance == null)
            {
                Debug.LogError("QuestController is missing!");
                return;
            }

            QuestController.Instance.AcceptQuest(selectedQuest.quest);

            questIndex = selectedQuestIndex;
            questState = QuestState.InProgress;
        }

        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        if (dialogueData.quests != null &&
            questIndex >= 0 &&
            questIndex < dialogueData.quests.Length)
        {
            QuestList selectedQuest = dialogueData.quests[questIndex];
            Completed comp = completed;

            if (selectedQuest != null &&
                selectedQuest.quest != null &&
                questState == QuestState.Completed &&
                QuestController.Instance != null &&
                !QuestController.Instance.IsQuestHandedIn(selectedQuest.quest.questID))
            {
                HandleQuestCompletion(selectedQuest.quest);
            }
        }

        StopAllCoroutines();

        isDialogueActive = false;

        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }

    void HandleQuestCompletion(Quest quest)
    {
        QuestController.Instance.HandInQuest(quest.questID);
    }
}
