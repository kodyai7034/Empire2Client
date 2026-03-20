using System;
using System.Collections.Generic;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side quest service. Registers message handlers, caches local quest state,
    /// exposes events for UI. UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientQuestService : MonoBehaviour
    {
        public static ClientQuestService Instance { get; private set; }

        // Cached local state
        private readonly List<QuestSyncInfo> activeQuests = new();
        private readonly HashSet<int> completedQuestIds = new();

        public IReadOnlyList<QuestSyncInfo> ActiveQuests => activeQuests;
        public IReadOnlyCollection<int> CompletedQuestIds => completedQuestIds;

        // Events for UI
        public event Action OnQuestLogUpdated;
        public event Action<int, int, int> OnQuestProgress; // questId, objectiveIndex, newProgress
        public event Action<QuestOfferInfo[], int[]> OnQuestOffered; // available, completable
        public event Action<bool, string> OnQuestResult;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            NetworkClient.RegisterHandler<QuestLogSyncMessage>(HandleQuestLogSync);
            NetworkClient.RegisterHandler<QuestProgressUpdateMessage>(HandleProgressUpdate);
            NetworkClient.RegisterHandler<QuestOfferMessage>(HandleQuestOffer);
            NetworkClient.RegisterHandler<QuestResultMessage>(HandleQuestResult);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<QuestLogSyncMessage>();
                NetworkClient.UnregisterHandler<QuestProgressUpdateMessage>();
                NetworkClient.UnregisterHandler<QuestOfferMessage>();
                NetworkClient.UnregisterHandler<QuestResultMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleQuestLogSync(QuestLogSyncMessage msg)
        {
            activeQuests.Clear();
            if (msg.quests != null)
                activeQuests.AddRange(msg.quests);

            completedQuestIds.Clear();
            if (msg.completedQuestIds != null)
            {
                foreach (int id in msg.completedQuestIds)
                    completedQuestIds.Add(id);
            }

            OnQuestLogUpdated?.Invoke();
        }

        private void HandleProgressUpdate(QuestProgressUpdateMessage msg)
        {
            for (int i = 0; i < activeQuests.Count; i++)
            {
                if (activeQuests[i].state.questId != msg.questId) continue;

                var info = activeQuests[i];
                var state = info.state;
                if (msg.objectiveIndex >= 0 && msg.objectiveIndex < state.objectiveProgress.Length)
                {
                    state.objectiveProgress[msg.objectiveIndex] = msg.newProgress;
                    info.state = state;
                    activeQuests[i] = info;
                }
                break;
            }

            OnQuestProgress?.Invoke(msg.questId, msg.objectiveIndex, msg.newProgress);
            OnQuestLogUpdated?.Invoke();
        }

        private void HandleQuestOffer(QuestOfferMessage msg)
        {
            OnQuestOffered?.Invoke(msg.availableQuests, msg.completableQuestIds);
        }

        private void HandleQuestResult(QuestResultMessage msg)
        {
            OnQuestResult?.Invoke(msg.success, msg.message);
        }

        // ── Public API (called by UI) ────────────────────────────

        public void RequestAbandonQuest(int questId)
        {
            NetworkClient.Send(new QuestAbandonRequestMessage { questId = questId });
        }

        public QuestSyncInfo? GetActiveQuest(int questId)
        {
            for (int i = 0; i < activeQuests.Count; i++)
            {
                if (activeQuests[i].state.questId == questId)
                    return activeQuests[i];
            }
            return null;
        }

        public bool IsQuestCompleted(int questId) => completedQuestIds.Contains(questId);
    }
}
