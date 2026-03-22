using System;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side crafting service. Registers message handlers, caches station state,
    /// exposes events for UI. UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientCraftingService : MonoBehaviour
    {
        public static ClientCraftingService Instance { get; private set; }

        // Cached state
        public bool IsStationOpen { get; private set; }
        public uint CurrentStationNetId { get; private set; }
        public Tradeskill CurrentTradeskill { get; private set; }
        public int PlayerSkill { get; private set; }
        public CraftingRecipeInfo[] Recipes { get; private set; }

        // Events for UI
        public event Action<CraftingStationOpenMessage> OnStationOpened;
        public event Action<bool, string, int> OnCraftingResult; // success, message, newSkillLevel

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            NetworkClient.RegisterHandler<CraftingStationOpenMessage>(HandleStationOpen);
            NetworkClient.RegisterHandler<CraftingResultMessage>(HandleCraftingResult);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<CraftingStationOpenMessage>();
                NetworkClient.UnregisterHandler<CraftingResultMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleStationOpen(CraftingStationOpenMessage msg)
        {
            IsStationOpen = true;
            CurrentStationNetId = msg.stationNetId;
            CurrentTradeskill = msg.tradeskill;
            PlayerSkill = msg.playerSkill;
            Recipes = msg.recipes;
            OnStationOpened?.Invoke(msg);
        }

        private void HandleCraftingResult(CraftingResultMessage msg)
        {
            if (msg.success)
                PlayerSkill = msg.newSkillLevel;
            OnCraftingResult?.Invoke(msg.success, msg.message, msg.newSkillLevel);
        }

        // ── Public API (called by UI) ────────────────────────────

        public void CloseStation()
        {
            IsStationOpen = false;
            CurrentStationNetId = 0;
            Recipes = null;
        }
    }
}
