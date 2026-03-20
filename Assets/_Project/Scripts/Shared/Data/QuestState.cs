using System;

namespace Empire2.Shared.Data
{
    [Serializable]
    public struct QuestObjectiveData
    {
        public QuestObjectiveType objectiveType;
        public string targetId;
        public int requiredCount;
        public string description;
    }

    [Serializable]
    public struct ActiveQuestState
    {
        public int questId;
        public int[] objectiveProgress;

        public bool IsObjectiveComplete(int index, int requiredCount)
        {
            return index >= 0 && index < objectiveProgress.Length && objectiveProgress[index] >= requiredCount;
        }

        public bool AreAllObjectivesComplete(QuestObjectiveData[] objectives)
        {
            if (objectives == null || objectiveProgress == null) return false;
            if (objectiveProgress.Length != objectives.Length) return false;
            for (int i = 0; i < objectives.Length; i++)
            {
                if (objectiveProgress[i] < objectives[i].requiredCount)
                    return false;
            }
            return true;
        }
    }
}
