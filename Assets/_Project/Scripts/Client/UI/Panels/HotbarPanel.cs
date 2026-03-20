using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.NetworkBehaviours;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// 8-slot ability hotbar at the bottom of the screen.
    /// Each slot shows ability name, keybind (1-8), and cooldown overlay.
    /// Subscribes to AbilityUIService for cooldown updates.
    /// Input handled by PlayerAbilities directly — this is display only.
    /// </summary>
    public class HotbarPanel : UIPanel
    {
        private const int SlotCount = 8;

        [Header("Hotbar")]
        [SerializeField] private Text[] slotNames = new Text[SlotCount];
        [SerializeField] private Text[] slotKeybinds = new Text[SlotCount];
        [SerializeField] private Image[] cooldownOverlays = new Image[SlotCount];
        [SerializeField] private Text[] cooldownTimers = new Text[SlotCount];

        private float[] cooldownDurations = new float[SlotCount];
        private float[] cooldownRemaining = new float[SlotCount];
        private bool initialized;

        protected override void Awake()
        {
            base.Awake();

            var svc = AbilityUIService.Instance;
            if (svc != null)
                svc.OnCooldownStarted += OnCooldownStarted;
        }

        protected override void Start()
        {
            base.Start();
            PopulateSlots();
        }

        protected override void OnDestroy()
        {
            var svc = AbilityUIService.Instance;
            if (svc != null)
                svc.OnCooldownStarted -= OnCooldownStarted;

            base.OnDestroy();
        }

        private void Update()
        {
            TickCooldowns();
        }

        // ── Slot Population ────────────────────────────────────────

        /// <summary>
        /// Populate slots from the local player's known abilities.
        /// Called on Start and can be re-called if abilities change.
        /// </summary>
        public void PopulateSlots()
        {
            var localPlayer = FindLocalPlayerAbilities();
            if (localPlayer == null || localPlayer.knownAbilities == null)
            {
                // Clear all slots
                for (int i = 0; i < SlotCount; i++)
                    SetSlotEmpty(i);
                return;
            }

            for (int i = 0; i < SlotCount; i++)
            {
                if (i < localPlayer.knownAbilities.Length && localPlayer.knownAbilities[i] != null)
                {
                    var ability = localPlayer.knownAbilities[i];
                    if (slotNames[i] != null)
                        slotNames[i].text = ability.abilityName;
                    if (slotKeybinds[i] != null)
                        slotKeybinds[i].text = (i + 1).ToString();
                }
                else
                {
                    SetSlotEmpty(i);
                }
            }

            initialized = true;
        }

        private void SetSlotEmpty(int index)
        {
            if (slotNames[index] != null) slotNames[index].text = "";
            if (slotKeybinds[index] != null) slotKeybinds[index].text = "";
            if (cooldownOverlays[index] != null) cooldownOverlays[index].fillAmount = 0f;
            if (cooldownTimers[index] != null) cooldownTimers[index].text = "";
        }

        // ── Cooldown Display ───────────────────────────────────────

        private void OnCooldownStarted(int abilityIndex, float duration)
        {
            if (abilityIndex < 0 || abilityIndex >= SlotCount) return;
            cooldownDurations[abilityIndex] = duration;
            cooldownRemaining[abilityIndex] = duration;
        }

        private void TickCooldowns()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (cooldownRemaining[i] <= 0f) continue;

                cooldownRemaining[i] -= Time.deltaTime;

                if (cooldownRemaining[i] <= 0f)
                {
                    cooldownRemaining[i] = 0f;
                    if (cooldownOverlays[i] != null) cooldownOverlays[i].fillAmount = 0f;
                    if (cooldownTimers[i] != null) cooldownTimers[i].text = "";
                }
                else
                {
                    float fill = cooldownRemaining[i] / cooldownDurations[i];
                    if (cooldownOverlays[i] != null) cooldownOverlays[i].fillAmount = fill;
                    if (cooldownTimers[i] != null) cooldownTimers[i].text = $"{cooldownRemaining[i]:F0}";
                }
            }

            // Retry population if not yet initialized (player may not exist on first frame)
            if (!initialized)
                PopulateSlots();
        }

        // ── Helpers ────────────────────────────────────────────────

        private PlayerAbilities FindLocalPlayerAbilities()
        {
            var localNetId = EntityLookup.GetLocalPlayerNetId();
            if (localNetId == 0) return null;
            return EntityLookup.FindComponent<PlayerAbilities>(localNetId);
        }
    }
}
