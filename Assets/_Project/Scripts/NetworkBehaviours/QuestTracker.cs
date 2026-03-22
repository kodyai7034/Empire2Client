using System.Collections.Generic;
using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Per-player quest tracking. Server-authoritative.
    /// Tracks active quests with per-objective progress and completed quest history.
    /// Subscribes to game events for automatic objective progression.
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    public class QuestTracker : NetworkBehaviour
    {
        public const int MaxActiveQuests = 20;

        // Server-only state
        private readonly List<ActiveQuestState> activeQuests = new();
        private readonly HashSet<int> completedQuestIds = new();
        private PlayerCharacter playerCharacter;

        private void Awake()
        {
            playerCharacter = GetComponent<PlayerCharacter>();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            EventBus.Subscribe<EntityDiedEvent>(OnEntityDied);
            EventBus.Subscribe<ItemLootedEvent>(OnItemLooted);
        }

        public override void OnStopServer()
        {
            EventBus.Unsubscribe<EntityDiedEvent>(OnEntityDied);
            EventBus.Unsubscribe<ItemLootedEvent>(OnItemLooted);
            base.OnStopServer();
        }

        // ── Initialization (from saved data) ────────────────────

        [Server]
        public void InitializeFromSave(string questJson)
        {
            QuestSerializer.Deserialize(questJson, out var loaded, out var completed);
            activeQuests.Clear();
            activeQuests.AddRange(loaded);
            completedQuestIds.Clear();
            foreach (int id in completed)
                completedQuestIds.Add(id);
        }

        [Server]
        public void SendFullSync()
        {
            if (connectionToClient == null) return;

            var syncInfos = new QuestSyncInfo[activeQuests.Count];
            for (int i = 0; i < activeQuests.Count; i++)
            {
                var quest = GameDatabases.Instance.questDatabase?.GetQuest(activeQuests[i].questId);
                syncInfos[i] = new QuestSyncInfo
                {
                    state = activeQuests[i],
                    questName = quest?.questName ?? "Unknown Quest",
                    description = quest?.description ?? "",
                    objectives = quest?.objectives
                };
            }

            connectionToClient.Send(new QuestLogSyncMessage
            {
                quests = syncInfos,
                completedQuestIds = new List<int>(completedQuestIds).ToArray()
            });
        }

        // ── Serialization for save ──────────────────────────────

        public string SerializeForSave()
        {
            return QuestSerializer.Serialize(activeQuests, completedQuestIds);
        }

        // ── Quest Acceptance ────────────────────────────────────

        [Server]
        public bool CanAcceptQuest(QuestDefinition quest)
        {
            if (quest == null) return false;
            if (activeQuests.Count >= MaxActiveQuests) return false;
            if (completedQuestIds.Contains(quest.questId)) return false;
            if (GetActiveQuestIndex(quest.questId) >= 0) return false;
            if (playerCharacter.level < quest.requiredLevel) return false;

            if (quest.prerequisiteQuestIds != null)
            {
                foreach (int preReqId in quest.prerequisiteQuestIds)
                {
                    if (!completedQuestIds.Contains(preReqId))
                        return false;
                }
            }

            return true;
        }

        [Server]
        public bool AcceptQuest(int questId)
        {
            var quest = GameDatabases.Instance.questDatabase?.GetQuest(questId);
            if (!CanAcceptQuest(quest)) return false;

            var state = new ActiveQuestState
            {
                questId = questId,
                objectiveProgress = new int[quest.objectives?.Length ?? 0]
            };

            // Check CollectItem objectives for items already in inventory
            if (quest.objectives != null)
            {
                var inventory = GetComponent<PlayerInventory>();
                for (int i = 0; i < quest.objectives.Length; i++)
                {
                    if (quest.objectives[i].objectiveType == QuestObjectiveType.CollectItem && inventory != null)
                    {
                        if (int.TryParse(quest.objectives[i].targetId, out int itemId))
                            state.objectiveProgress[i] = inventory.CountItem(itemId);
                    }
                }
            }

            activeQuests.Add(state);
            return true;
        }

        // ── Quest Completion ────────────────────────────────────

        [Server]
        public bool IsQuestComplete(int questId)
        {
            int idx = GetActiveQuestIndex(questId);
            if (idx < 0) return false;
            var quest = GameDatabases.Instance.questDatabase?.GetQuest(questId);
            if (quest?.objectives == null) return false;
            return activeQuests[idx].AreAllObjectivesComplete(quest.objectives);
        }

        [Server]
        public bool CompleteQuest(int questId)
        {
            int idx = GetActiveQuestIndex(questId);
            if (idx < 0) return false;
            activeQuests.RemoveAt(idx);
            completedQuestIds.Add(questId);
            return true;
        }

        [Server]
        public bool AbandonQuest(int questId)
        {
            int idx = GetActiveQuestIndex(questId);
            if (idx < 0) return false;
            activeQuests.RemoveAt(idx);
            return true;
        }

        public bool IsQuestCompleted(int questId) => completedQuestIds.Contains(questId);

        // ── Objective Progress (Event-Driven) ───────────────────

        private void OnEntityDied(EntityDiedEvent evt)
        {
            // Only process kills by this player
            if (evt.KillerNetId != netId) return;

            // Get mob type from killed entity
            if (!NetworkServer.spawned.TryGetValue(evt.EntityNetId, out var deadIdentity)) return;
            var mobIdentity = deadIdentity.GetComponent<MobIdentity>();
            if (mobIdentity == null) return;
            string mobName = mobIdentity.syncMobName;

            UpdateObjectives(QuestObjectiveType.KillCount, mobName);
        }

        private void OnItemLooted(ItemLootedEvent evt)
        {
            if (evt.PlayerNetId != netId) return;
            UpdateObjectives(QuestObjectiveType.CollectItem, evt.ItemId.ToString());
        }

        [Server]
        public void OnTalkedToNpc(string npcId)
        {
            UpdateObjectives(QuestObjectiveType.TalkToNPC, npcId);
        }

        [Server]
        public void OnReachedLocation(string locationId)
        {
            UpdateObjectives(QuestObjectiveType.ReachLocation, locationId);
        }

        [Server]
        private void UpdateObjectives(QuestObjectiveType type, string targetId)
        {
            for (int q = 0; q < activeQuests.Count; q++)
            {
                var quest = GameDatabases.Instance.questDatabase?.GetQuest(activeQuests[q].questId);
                if (quest?.objectives == null) continue;

                var state = activeQuests[q];
                bool anyProgress = false;

                for (int o = 0; o < quest.objectives.Length; o++)
                {
                    var obj = quest.objectives[o];
                    if (obj.objectiveType != type) continue;
                    if (obj.targetId != targetId) continue;
                    if (state.objectiveProgress[o] >= obj.requiredCount) continue;

                    state.objectiveProgress[o]++;
                    anyProgress = true;

                    // Sync progress to client
                    connectionToClient?.Send(new QuestProgressUpdateMessage
                    {
                        questId = state.questId,
                        objectiveIndex = o,
                        newProgress = state.objectiveProgress[o]
                    });

                    EventBus.Publish(new QuestProgressEvent(
                        netId, state.questId, o, state.objectiveProgress[o], obj.requiredCount));
                }

                if (anyProgress)
                {
                    activeQuests[q] = state;

                    // Check if all objectives complete
                    if (state.AreAllObjectivesComplete(quest.objectives))
                    {
                        EventBus.Publish(new QuestCompletedEvent(netId, state.questId));
                    }
                }
            }
        }

        // ── Helpers ─────────────────────────────────────────────

        private int GetActiveQuestIndex(int questId)
        {
            for (int i = 0; i < activeQuests.Count; i++)
            {
                if (activeQuests[i].questId == questId) return i;
            }
            return -1;
        }

        public IReadOnlyList<ActiveQuestState> GetActiveQuests() => activeQuests;
        public IReadOnlyCollection<int> GetCompletedQuestIds() => completedQuestIds;
    }
}
