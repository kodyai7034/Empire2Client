using UnityEngine;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "QuestDatabase", menuName = "Empire2/Quest Database")]
    public class QuestDatabase : ScriptableObject
    {
        public QuestDefinition[] quests;

        public QuestDefinition GetQuest(int questId)
        {
            if (quests == null) return null;
            foreach (var q in quests)
            {
                if (q != null && q.questId == questId)
                    return q;
            }
            return null;
        }

        public int Count => quests != null ? quests.Length : 0;
    }
}
