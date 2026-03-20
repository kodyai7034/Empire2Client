using System.Collections.Generic;
using System.Text;
using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Serializes quest state to/from a flat string format (no nested JSON).
    /// Format: "active:1:3|0|1,2:5|5;done:5,8,12"
    /// Active quests: questId:progress|progress|..., separated by commas.
    /// Completed IDs: comma-separated integers after "done:".
    /// Sections separated by ";".
    /// </summary>
    public static class QuestSerializer
    {
        public static string Serialize(List<ActiveQuestState> activeQuests, HashSet<int> completedIds)
        {
            var sb = new StringBuilder("active:");

            if (activeQuests != null)
            {
                for (int i = 0; i < activeQuests.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    var q = activeQuests[i];
                    sb.Append(q.questId).Append(':');
                    if (q.objectiveProgress != null)
                    {
                        for (int j = 0; j < q.objectiveProgress.Length; j++)
                        {
                            if (j > 0) sb.Append('|');
                            sb.Append(q.objectiveProgress[j]);
                        }
                    }
                }
            }

            sb.Append(";done:");

            if (completedIds != null)
            {
                bool first = true;
                foreach (int id in completedIds)
                {
                    if (!first) sb.Append(',');
                    sb.Append(id);
                    first = false;
                }
            }

            return sb.ToString();
        }

        public static void Deserialize(string data, out List<ActiveQuestState> activeQuests, out HashSet<int> completedIds)
        {
            activeQuests = new List<ActiveQuestState>();
            completedIds = new HashSet<int>();

            if (string.IsNullOrEmpty(data) || data == "{}")
                return;

            string[] sections = data.Split(';');

            foreach (string section in sections)
            {
                if (section.StartsWith("active:"))
                {
                    string activeStr = section.Substring("active:".Length);
                    if (string.IsNullOrEmpty(activeStr)) continue;

                    string[] questEntries = activeStr.Split(',');
                    foreach (string entry in questEntries)
                    {
                        if (string.IsNullOrEmpty(entry)) continue;

                        // Format: questId:progress|progress|...
                        int colonIdx = entry.IndexOf(':');
                        if (colonIdx < 0) continue;

                        if (!int.TryParse(entry.Substring(0, colonIdx), out int questId)) continue;
                        if (questId <= 0) continue;

                        string progressStr = entry.Substring(colonIdx + 1);
                        int[] progress;

                        if (string.IsNullOrEmpty(progressStr))
                        {
                            progress = new int[0];
                        }
                        else
                        {
                            string[] parts = progressStr.Split('|');
                            progress = new int[parts.Length];
                            for (int i = 0; i < parts.Length; i++)
                            {
                                int.TryParse(parts[i], out progress[i]);
                            }
                        }

                        activeQuests.Add(new ActiveQuestState
                        {
                            questId = questId,
                            objectiveProgress = progress
                        });
                    }
                }
                else if (section.StartsWith("done:"))
                {
                    string doneStr = section.Substring("done:".Length);
                    if (string.IsNullOrEmpty(doneStr)) continue;

                    foreach (string part in doneStr.Split(','))
                    {
                        if (int.TryParse(part.Trim(), out int id))
                            completedIds.Add(id);
                    }
                }
            }
        }
    }
}
