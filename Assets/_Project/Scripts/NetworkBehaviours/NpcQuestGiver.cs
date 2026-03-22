using System.Collections.Generic;
using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// NPC quest giver. Players target and interact to see available quests,
    /// accept new quests, and turn in completed quests.
    /// Same interaction pattern as NpcVendor.
    /// </summary>
    public class NpcQuestGiver : NetworkBehaviour
    {
        [Header("NPC Config")]
        [SerializeField] private string npcId;
        [SerializeField] private float interactionRange = 10f;

        private Transform cachedNameplate;

        [SyncVar] public string npcName;

        // ── Commands ────────────────────────────────────────────

        [Command(requiresAuthority = false)]
        public void CmdInteract(NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;

            var tracker = sender.identity.GetComponent<QuestTracker>();
            if (tracker == null) return;

            // Check TalkToNPC objectives
            tracker.OnTalkedToNpc(npcId);

            // Build available and completable quest lists
            var available = new List<QuestOfferInfo>();
            var completable = new List<int>();

            if (GameDatabases.Instance.questDatabase?.quests != null)
            {
                foreach (var quest in GameDatabases.Instance.questDatabase.quests)
                {
                    if (quest == null) continue;

                    // This NPC is the turn-in NPC and quest is complete
                    if (quest.turnInNpcId == npcId && tracker.IsQuestComplete(quest.questId))
                    {
                        completable.Add(quest.questId);
                        continue;
                    }

                    // This NPC is the giver and quest is available
                    if (quest.giverNpcId == npcId && tracker.CanAcceptQuest(quest))
                    {
                        available.Add(new QuestOfferInfo
                        {
                            questId = quest.questId,
                            questName = quest.questName,
                            description = quest.description,
                            objectives = quest.objectives,
                            rewardXP = quest.rewardXP,
                            rewardGold = quest.rewardGold,
                            rewardItemIds = quest.rewardItemIds
                        });
                    }
                }
            }

            if (available.Count > 0 || completable.Count > 0)
            {
                sender.Send(new QuestOfferMessage
                {
                    npcNetId = netId,
                    availableQuests = available.ToArray(),
                    completableQuestIds = completable.ToArray()
                });
            }
        }

        [Command(requiresAuthority = false)]
        public void CmdAcceptQuest(int questId, NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;

            // Validate this NPC actually offers this quest
            var quest = GameDatabases.Instance.questDatabase?.GetQuest(questId);
            if (quest == null || quest.giverNpcId != npcId) return;

            var tracker = sender.identity.GetComponent<QuestTracker>();
            if (tracker == null) return;

            if (tracker.AcceptQuest(questId))
            {
                sender.Send(new QuestResultMessage { success = true, message = "Quest accepted." });
                tracker.SendFullSync();
            }
            else
            {
                sender.Send(new QuestResultMessage { success = false, message = "Cannot accept this quest." });
            }
        }

        [Command(requiresAuthority = false)]
        public void CmdTurnInQuest(int questId, NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;

            var quest = GameDatabases.Instance.questDatabase?.GetQuest(questId);
            if (quest == null || quest.turnInNpcId != npcId) return;

            var tracker = sender.identity.GetComponent<QuestTracker>();
            if (tracker == null || !tracker.IsQuestComplete(questId)) return;

            // Check inventory space for item rewards
            if (quest.rewardItemIds != null && quest.rewardItemIds.Length > 0)
            {
                var inventory = sender.identity.GetComponent<PlayerInventory>();
                if (inventory != null && !inventory.HasFreeSlots(quest.rewardItemIds.Length))
                {
                    sender.Send(new QuestResultMessage { success = false, message = "Inventory full." });
                    return;
                }
            }

            // Complete the quest FIRST (prevents double turn-in race condition)
            if (!tracker.CompleteQuest(questId))
            {
                sender.Send(new QuestResultMessage { success = false, message = "Cannot complete this quest." });
                return;
            }

            // Grant rewards after completion confirmed
            var pc = sender.identity.GetComponent<PlayerCharacter>();
            if (pc != null && quest.rewardGold > 0)
                pc.gold += quest.rewardGold;

            var progression = sender.identity.GetComponent<PlayerProgression>();
            if (progression != null && quest.rewardXP > 0)
                progression.AwardXP(quest.rewardXP);

            if (quest.rewardItemIds != null)
            {
                var inventory = sender.identity.GetComponent<PlayerInventory>();
                if (inventory != null)
                {
                    foreach (int itemId in quest.rewardItemIds)
                        inventory.AddItem(itemId, 1);
                }
            }
            tracker.SendFullSync();

            sender.Send(new QuestResultMessage { success = true, message = $"Quest complete! Rewards granted." });
        }

        // ── Helpers ─────────────────────────────────────────────

        private bool IsInRange(Transform playerTransform)
        {
            return Vector3.Distance(transform.position, playerTransform.position) <= interactionRange;
        }

        // ── Client Nameplate ────────────────────────────────────

        public override void OnStartClient()
        {
            base.OnStartClient();
            CreateNameplate();
        }

        private void CreateNameplate()
        {
            var canvasObj = new GameObject("QuestGiverNameplate");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = new Vector3(0f, 2.5f, 0f);
            cachedNameplate = canvasObj.transform;

            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;

            var rect = canvasObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 30f);
            rect.localScale = Vector3.one * 0.01f;

            var textObj = new GameObject("NameText");
            textObj.transform.SetParent(canvasObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textObj.AddComponent<UnityEngine.UI.Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(1f, 1f, 0.2f); // Yellow = quest giver
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.text = string.IsNullOrEmpty(npcName) ? "Quest Giver" : npcName;

            var outline = textObj.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1, -1);
        }

        private void Update()
        {
            if (isClient)
            {
                if (cachedNameplate != null && Camera.main != null)
                    cachedNameplate.rotation = Camera.main.transform.rotation;
            }
        }
    }
}
