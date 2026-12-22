using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }
    public List<QuestProgress> activeQuests = new();
    private QuestUI questUI;
    private MagicUpgrades magic;
    private Completed[] comps;

    public List<string> handinQuestIDs = new();
     
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        questUI = FindFirstObjectByType<QuestUI>();
        magic = FindFirstObjectByType<MagicUpgrades>();
        comps = FindObjectsByType<Completed>(FindObjectsSortMode.None);
    }

    private void Start()
    {
        if (InventoryController.Instance != null)
        {
            InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests;
        }
        else
        {
            Debug.LogError("InventoryController.Instance is null");
        }
    }

    public void AcceptQuest(Quest quest)
    {
        if (quest == null)
        {
            return;
        }

        if (IsQuestActive(quest.questID)) return;

        activeQuests.Add(new QuestProgress(quest));

        CheckInventoryForQuests();

        questUI.UpdateQuestUI();
    }

    public void LevelUpgrade(Quest quest)
    {
        if (!quest.upgradesLevel) return;

        int newLevel = 0;

        switch (quest.magicType)
        {
            case MagicType.Fire:
                magic.fireLevel++;
                newLevel = magic.fireLevel;
                break;

            case MagicType.Ice:
                magic.iceLevel++;
                newLevel = magic.iceLevel;
                break;

            case MagicType.Arbor:
                magic.arborLevel++;
                newLevel = magic.arborLevel;
                break;

            case MagicType.Terra:
                magic.terraLevel++;
                newLevel = magic.terraLevel;
                break;

            default:
                return;
        }

        foreach (Completed comp in comps)
        {
            if (comp.magicType.ToString() == quest.magicType.ToString()
                && comp.magicLevel == newLevel)
            {
                comp.SetCompleted(true);
            }
        }
    }

    public bool IsQuestActive(string questID) => activeQuests.Exists(q => q.QuestID == questID);

    public void CheckInventoryForQuests()
    {
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();

        foreach (QuestProgress quest in activeQuests)
        {
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.CollectItem) continue;
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue;

                int newAmount = itemCounts.TryGetValue(itemID, out int count) ? Mathf.Min(count, questObjective.requiredAmount) : 0;

                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
        }

        questUI.UpdateQuestUI();
    }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questID);
        return quest != null && quest.objectives.TrueForAll(o => o.IsCompleted);
    }

    public void HandInQuest(string questID)
    {
        if (!RemovedRequiredItemsFromInventory(questID))
        {
            return;
        }

        QuestProgress questProgress = activeQuests.Find(q => q.QuestID == questID);
        if (questProgress != null)
        {
            LevelUpgrade(questProgress.quest);

            handinQuestIDs.Add(questID);
            activeQuests.Remove(questProgress);
            questUI.UpdateQuestUI();
        }

    }

    public bool IsQuestHandedIn(string questID)
    {
        return handinQuestIDs.Contains(questID);
    }

    public bool RemovedRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questID);
        if (quest == null) return false;

        Dictionary<int, int> requiredItems = new();

        foreach (QuestObjective questObjective in quest.objectives)
        {
            if (questObjective.type == ObjectiveType.CollectItem && int.TryParse(questObjective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = questObjective.requiredAmount;
            }
        }

        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach (var item in requiredItems)
        {
            if (itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                return false;
            }
        }

        foreach (var itemRequirement in requiredItems)
        {
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value);
        }
        return true;
    }

    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activeQuests = savedQuests ?? new();

        activeQuests.RemoveAll(q => q == null || q.quest == null);

        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }
}
