using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewQuest", menuName = "Empire2/Quest Definition")]
    public class QuestDefinition : ScriptableObject
    {
        [Header("Identity")]
        public int questId;
        public string questName;
        [TextArea(3, 6)] public string description;

        [Header("Objectives")]
        public QuestObjectiveData[] objectives;

        [Header("Rewards")]
        public int rewardXP;
        public int rewardGold;
        public int[] rewardItemIds;

        [Header("Prerequisites")]
        public int requiredLevel;
        public int[] prerequisiteQuestIds;

        [Header("NPCs")]
        public string giverNpcId;
        public string turnInNpcId;
    }
}
