using Empire2.Client.UI.Core;
using Empire2.NetworkBehaviours;
using Empire2.Shared.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Draggable/resizable HUD panel showing HP, Mana, Endurance bars with level and name.
    /// Subscribes to LocalPlayerSpawnedEvent to find the local player.
    /// No Mirror import — receives GameObject directly via event.
    /// </summary>
    public class HUDPanel : UIPanel
    {
        [Header("HUD Elements")]
        [SerializeField] private Slider hpBar;
        [SerializeField] private Slider manaBar;
        [SerializeField] private Slider enduranceBar;
        [SerializeField] private Text hpText;
        [SerializeField] private Text manaText;
        [SerializeField] private Text enduranceText;
        [SerializeField] private Text levelText;
        [SerializeField] private Text nameText;

        private PlayerCharacter localPlayer;
        private PlayerResources localResources;
        private float nextFallbackSearch;

        protected override void Awake()
        {
            base.Awake();
            EventBus.Subscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
        }

        protected override void OnDestroy()
        {
            EventBus.Unsubscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
            base.OnDestroy();
        }

        private void OnLocalPlayerSpawned(LocalPlayerSpawnedEvent evt)
        {
            if (evt.PlayerObject != null)
            {
                localPlayer = evt.PlayerObject.GetComponent<PlayerCharacter>();
                localResources = evt.PlayerObject.GetComponent<PlayerResources>();
            }
        }

        private void Update()
        {
            // Fallback: if we missed the event (host mode timing, reconnect),
            // search for existing local player every 0.5s. No Mirror import — uses Unity API only.
            if (localPlayer == null)
            {
                if (Time.time < nextFallbackSearch) return;
                nextFallbackSearch = Time.time + 0.5f;

                foreach (var pc in FindObjectsByType<PlayerCharacter>(FindObjectsSortMode.None))
                {
                    if (pc.isLocalPlayer)
                    {
                        localPlayer = pc;
                        localResources = pc.GetComponent<PlayerResources>();
                        break;
                    }
                }
                if (localPlayer == null) return;
            }

            if (localResources != null)
            {
                UpdateBar(hpBar, hpText, localResources.currentHP, localResources.maxHP);
                UpdateBar(manaBar, manaText, localResources.currentMana, localResources.maxMana);
                UpdateBar(enduranceBar, enduranceText, localResources.currentEndurance, localResources.maxEndurance);
            }

            if (levelText != null)
                levelText.text = $"Level {localPlayer.level}";

            if (nameText != null)
                nameText.text = localPlayer.characterName;
        }

        private static void UpdateBar(Slider bar, Text label, int current, int max)
        {
            if (bar != null && max > 0)
                bar.value = (float)current / max;

            if (label != null)
                label.text = $"{current}/{max}";
        }
    }
}
