using UnityEngine;
using System.Collections.Generic;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }
    public List<QuestProgress> activeQuests = new();
    private QuestUI questUI;
    private MagicUpgrades magic;
    private Completed comp;

    public List<string> handinQuestIDs = new();
     
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        questUI = FindFirstObjectByType<QuestUI>();
        magic = FindFirstObjectByType<MagicUpgrades>();
        comp = FindFirstObjectByType<Completed>();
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
        if (quest.upgradesLevel == true)
        {
            if (quest.magicType == MagicType.Fire)
            {
                magic.fireLevel += 1;
                if (comp.magicType == Completed.MagicType.Fire && comp.magicLevel == magic.fireLevel)
                {
                    comp.IsCompleted = true;
                }
            }
            if (quest.magicType == MagicType.Ice)
            {
                magic.iceLevel += 1;
                if (comp.magicType == Completed.MagicType.Ice && comp.magicLevel == magic.iceLevel)
                {
                    comp.IsCompleted = true;
                }
            }
            if (quest.magicType == MagicType.Arbor)
            {
                magic.arborLevel += 1;
                if (comp.magicType == Completed.MagicType.Arbor && comp.magicLevel == magic.arborLevel)
                {
                    comp.IsCompleted = true;
                }
            }
            if (quest.magicType == MagicType.Terra)
            {
                magic.terraLevel += 1;
                if (comp.magicType == Completed.MagicType.Terra && comp.magicLevel == magic.terraLevel)
                {
                    comp.IsCompleted = true;
                }
            }
            if (quest.magicType == MagicType.Torment)
            {
                magic.tormentLevel += 1;
                if (comp.magicType == Completed.MagicType.Torment && comp.magicLevel == magic.tormentLevel)
                {
                    comp.IsCompleted = true;
                }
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
