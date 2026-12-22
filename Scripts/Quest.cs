using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(menuName = "Quests/Quest")]

public class Quest : ScriptableObject
{
    public string questID;
    public string questName;
    public string description;
    public bool upgradesLevel;
    public MagicType magicType;
    public List<QuestObjective> objectives;

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(questID))
        {
            questID = questName + Guid.NewGuid().ToString();
        }
    }
}

public enum  MagicType { Fire, Ice, Arbor, Terra, Torment }

[System.Serializable]
public class QuestObjective
{
    public string objectiveID;
    public string description;
    public ObjectiveType type;
    public int requiredAmount;
    public int currentAmount;

    public bool IsCompleted => currentAmount >= requiredAmount;

    //    if (type == ObjectiveType.CollectItem)
    //    {
    //        public string objectID;
    //        public int requiredAmount;
    //        public int currentAmount;

    //}
    //    else if (type == ObjectiveType.DefeatEnemy)
    //    {
    //        public string enemyID;
    //        public int requiredAmount;
    //        public int currentAmount;

    //        public bool IsCompleted => currentAmount >= requiredAmount;
    //    }
    //    else if (type == ObjectiveType.ReachLocation)
    //    {
    //        public string locationID;
    //        public bool IsCompleted;
    //    }
    //    else if (type == ObjectiveType.TalkNPC)
    //    {
    //        public string npcID;
    //        public bool IsCompleted;
    //}

}

public enum ObjectiveType { CollectItem, DefeatEnemy, ReachLocation, TalkNPC, Custom }

[System.Serializable]
public class QuestProgress
{
    public Quest quest;
    public List<QuestObjective> objectives;

    public QuestProgress(Quest quest)
    {
        this.quest = quest;
        objectives = new List<QuestObjective>();

        foreach (var obj in quest.objectives)
        {
            //if (obj.type == ObjectiveType.CollectItem)
            //{
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,
                description = obj.description,
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = 0
            });
            //}
            //else if (obj.type == ObjectiveType.DefeatEnemy)
            //{
            //    objectives.Add(new QuestObjective
            //    {
            //        enemyID = obj.enemyID,
            //        description = obj.description,
            //        type = obj.type,
            //        requiredAmount = obj.requiredAmount,
            //        currentAmount = 0
            //    });
            //}
            //else if (obj.type == ObjectiveType.ReachLocation)
            //{
            //    objectives.Add(new QuestObjective
            //    {
            //        locationID = obj.locationID,
            //        description = obj.description,
            //        type = obj.type
            //    });
            //}
            //else if (obj.type == ObjectiveType.TalkNPC)
            //{
            //    objectives.Add(new QuestObjective
            //    {
            //        npcID = obj.npcID,
            //        description = obj.description,
            //        type = obj.type
            //    });
            //}
        }
    }

    public bool IsCompleted => objectives.TrueForAll(o => o.IsCompleted);

    public string QuestID => quest.questID;
}
