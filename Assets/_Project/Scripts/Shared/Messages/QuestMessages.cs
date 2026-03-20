using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    public struct QuestOfferInfo
    {
        public int questId;
        public string questName;
        public string description;
        public QuestObjectiveData[] objectives;
        public int rewardXP;
        public int rewardGold;
        public int[] rewardItemIds;
    }

    /// <summary>Server → Client: available quests from an NPC.</summary>
    public struct QuestOfferMessage : NetworkMessage
    {
        public uint npcNetId;
        public QuestOfferInfo[] availableQuests;
        public int[] completableQuestIds;
    }

    /// <summary>Server → Client: quest progress update.</summary>
    public struct QuestProgressUpdateMessage : NetworkMessage
    {
        public int questId;
        public int objectiveIndex;
        public int newProgress;
    }

    /// <summary>Display info for an active quest sent to the client.</summary>
    public struct QuestSyncInfo
    {
        public ActiveQuestState state;
        public string questName;
        public string description;
        public QuestObjectiveData[] objectives;
    }

    /// <summary>Server → Client: full quest state on spawn.</summary>
    public struct QuestLogSyncMessage : NetworkMessage
    {
        public QuestSyncInfo[] quests;
        public int[] completedQuestIds;
    }

    /// <summary>Server → Client: result of quest action.</summary>
    public struct QuestResultMessage : NetworkMessage
    {
        public bool success;
        public string message;
    }

    /// <summary>Client → Server: request to abandon a quest.</summary>
    public struct QuestAbandonRequestMessage : NetworkMessage
    {
        public int questId;
    }
}
