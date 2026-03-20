using System;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Bridges ability EventBus events to UI-friendly C# events.
    /// UI panels subscribe to this service — never to EventBus directly for ability events.
    /// Subscriptions in Awake/OnDestroy per constitution Principle VI.
    /// </summary>
    public class AbilityUIService : MonoBehaviour
    {
        public static AbilityUIService Instance { get; private set; }

        // ── UI Events ──────────────────────────────────────────────

        /// <summary>A spell cast started. UI shows cast bar.</summary>
        public event Action<string, float> OnCastStarted; // abilityName, castTime

        /// <summary>A spell cast completed. UI hides cast bar.</summary>
        public event Action OnCastCompleted;

        /// <summary>A spell cast was interrupted. UI hides cast bar.</summary>
        public event Action<string> OnCastInterrupted; // abilityName

        /// <summary>A cooldown started on an ability slot.</summary>
        public event Action<int, float> OnCooldownStarted; // abilityIndex, duration

        /// <summary>An effect was applied to the local player.</summary>
        public event Action<string, EffectType, float> OnEffectApplied; // abilityName, type, duration

        /// <summary>An effect expired on the local player.</summary>
        public event Action<string> OnEffectExpired; // abilityName

        private uint localPlayerNetId;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;

            EventBus.Subscribe<SpellCastStartEvent>(OnSpellCastStart);
            EventBus.Subscribe<SpellCastCompleteEvent>(OnSpellCastComplete);
            EventBus.Subscribe<SpellInterruptedEvent>(OnSpellInterrupted);
            EventBus.Subscribe<EffectAppliedEvent>(OnEffectAppliedEvent);
            EventBus.Subscribe<EffectExpiredEvent>(OnEffectExpiredEvent);
            EventBus.Subscribe<CooldownStartedEvent>(OnCooldownStartedEvent);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<SpellCastStartEvent>(OnSpellCastStart);
            EventBus.Unsubscribe<SpellCastCompleteEvent>(OnSpellCastComplete);
            EventBus.Unsubscribe<SpellInterruptedEvent>(OnSpellInterrupted);
            EventBus.Unsubscribe<EffectAppliedEvent>(OnEffectAppliedEvent);
            EventBus.Unsubscribe<EffectExpiredEvent>(OnEffectExpiredEvent);
            EventBus.Unsubscribe<CooldownStartedEvent>(OnCooldownStartedEvent);

            if (Instance == this)
                Instance = null;
        }

        private uint GetLocalNetId()
        {
            if (localPlayerNetId == 0)
                localPlayerNetId = EntityLookup.GetLocalPlayerNetId();
            return localPlayerNetId;
        }

        // ── EventBus Handlers ──────────────────────────────────────

        private void OnSpellCastStart(SpellCastStartEvent evt)
        {
            if (evt.CasterNetId != GetLocalNetId()) return;
            OnCastStarted?.Invoke(evt.AbilityName, evt.CastTime);
        }

        private void OnSpellCastComplete(SpellCastCompleteEvent evt)
        {
            if (evt.CasterNetId != GetLocalNetId()) return;
            OnCastCompleted?.Invoke();
        }

        private void OnSpellInterrupted(SpellInterruptedEvent evt)
        {
            if (evt.CasterNetId != GetLocalNetId()) return;
            OnCastInterrupted?.Invoke(evt.AbilityName);
        }

        private void OnEffectAppliedEvent(EffectAppliedEvent evt)
        {
            if (evt.TargetNetId != GetLocalNetId()) return;
            OnEffectApplied?.Invoke(evt.AbilityName, evt.EffectType, evt.Duration);
        }

        private void OnEffectExpiredEvent(EffectExpiredEvent evt)
        {
            if (evt.TargetNetId != GetLocalNetId()) return;
            OnEffectExpired?.Invoke(evt.AbilityName);
        }

        private void OnCooldownStartedEvent(CooldownStartedEvent evt)
        {
            OnCooldownStarted?.Invoke(evt.AbilityIndex, evt.Duration);
        }
    }
}
