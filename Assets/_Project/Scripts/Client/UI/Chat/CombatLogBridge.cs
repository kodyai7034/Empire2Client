using Empire2.Client.Services;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.Client.UI.Chat
{
    /// <summary>
    /// Subscribes to combat EventBus events and routes them to ChatService
    /// with appropriate channels (MyHits, IncomingHits, OtherHits, etc.).
    /// Uses EntityLookup for entity resolution — no direct Mirror dependency.
    /// </summary>
    public class CombatLogBridge : MonoBehaviour
    {
        private uint localPlayerNetId;

        private void Awake()
        {
            // Subscribe in Awake per constitution Principle VI
            EventBus.Subscribe<EntityDamagedEvent>(OnEntityDamaged);
            EventBus.Subscribe<EntityDiedEvent>(OnEntityDied);
            EventBus.Subscribe<LevelUpEvent>(OnLevelUp);
            EventBus.Subscribe<SpellCastCompleteEvent>(OnSpellCastComplete);
            EventBus.Subscribe<SpellResistedEvent>(OnSpellResisted);
            EventBus.Subscribe<SpellInterruptedEvent>(OnSpellInterrupted);
            EventBus.Subscribe<EffectAppliedEvent>(OnEffectApplied);
            EventBus.Subscribe<EffectExpiredEvent>(OnEffectExpired);
            EventBus.Subscribe<SystemMessageEvent>(OnSystemMessage);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<EntityDamagedEvent>(OnEntityDamaged);
            EventBus.Unsubscribe<EntityDiedEvent>(OnEntityDied);
            EventBus.Unsubscribe<LevelUpEvent>(OnLevelUp);
            EventBus.Unsubscribe<SpellCastCompleteEvent>(OnSpellCastComplete);
            EventBus.Unsubscribe<SpellResistedEvent>(OnSpellResisted);
            EventBus.Unsubscribe<SpellInterruptedEvent>(OnSpellInterrupted);
            EventBus.Unsubscribe<EffectAppliedEvent>(OnEffectApplied);
            EventBus.Unsubscribe<EffectExpiredEvent>(OnEffectExpired);
            EventBus.Unsubscribe<SystemMessageEvent>(OnSystemMessage);
        }

        private uint GetLocalNetId()
        {
            if (localPlayerNetId == 0)
                localPlayerNetId = EntityLookup.GetLocalPlayerNetId();
            return localPlayerNetId;
        }

        private void OnEntityDamaged(EntityDamagedEvent evt)
        {
            Debug.Log($"[CombatLogBridge] Damage event: attacker={evt.AttackerNetId} target={evt.TargetNetId} amount={evt.Amount}");

            var svc = ChatService.Instance;
            if (svc == null)
            {
                Debug.LogWarning("[CombatLogBridge] ChatService.Instance is null!");
                return;
            }

            var localId = GetLocalNetId();
            var attackerName = EntityLookup.GetEntityName(evt.AttackerNetId);
            var targetName = EntityLookup.GetEntityName(evt.TargetNetId);
            var msg = $"{attackerName} hits {targetName} for {evt.Amount} damage.";

            if (evt.AttackerNetId == localId)
                svc.PostLocalMessage(ChatChannel.MyHits, msg);
            else if (evt.TargetNetId == localId)
                svc.PostLocalMessage(ChatChannel.IncomingHits, msg);
            else
                svc.PostLocalMessage(ChatChannel.OtherHits, msg);
        }

        private void OnEntityDied(EntityDiedEvent evt)
        {
            var svc = ChatService.Instance;
            if (svc == null) return;

            var entityName = EntityLookup.GetEntityName(evt.EntityNetId);
            var killerName = EntityLookup.GetEntityName(evt.KillerNetId);
            svc.PostLocalMessage(ChatChannel.System, $"{entityName} has been slain by {killerName}.");
        }

        private void OnLevelUp(LevelUpEvent evt)
        {
            var localId = GetLocalNetId();
            if (evt.EntityNetId != localId) return;

            var svc = ChatService.Instance;
            if (svc == null) return;

            svc.PostLocalMessage(ChatChannel.GameMessages, $"You have reached level {evt.NewLevel}!");
        }

        // ── Spell Events ──────────────────────────────────────────

        private void OnSpellCastComplete(SpellCastCompleteEvent evt)
        {
            var svc = ChatService.Instance;
            if (svc == null) return;

            var localId = GetLocalNetId();
            var casterName = EntityLookup.GetEntityName(evt.CasterNetId);
            var targetName = EntityLookup.GetEntityName(evt.TargetNetId);

            if (evt.CasterNetId == localId)
                svc.PostLocalMessage(ChatChannel.MyHits, $"You cast {evt.AbilityName} on {targetName}.");
            else if (evt.TargetNetId == localId)
                svc.PostLocalMessage(ChatChannel.IncomingHits, $"{casterName} casts {evt.AbilityName} on you.");
            else
                svc.PostLocalMessage(ChatChannel.OtherHits, $"{casterName} casts {evt.AbilityName} on {targetName}.");
        }

        private void OnSpellResisted(SpellResistedEvent evt)
        {
            var svc = ChatService.Instance;
            if (svc == null) return;

            var localId = GetLocalNetId();
            var targetName = EntityLookup.GetEntityName(evt.TargetNetId);
            var resistWord = evt.FullResist ? "fully resisted" : "partially resisted";

            if (evt.CasterNetId == localId)
                svc.PostLocalMessage(ChatChannel.MyMisses, $"{targetName} {resistWord} your {evt.AbilityName}!");
            else if (evt.TargetNetId == localId)
                svc.PostLocalMessage(ChatChannel.System, $"You {resistWord} {evt.AbilityName}!");
        }

        private void OnSpellInterrupted(SpellInterruptedEvent evt)
        {
            var localId = GetLocalNetId();
            if (evt.CasterNetId != localId) return;

            var svc = ChatService.Instance;
            if (svc == null) return;

            svc.PostLocalMessage(ChatChannel.System, $"Your {evt.AbilityName} was interrupted!");
        }

        private void OnEffectApplied(EffectAppliedEvent evt)
        {
            var localId = GetLocalNetId();
            if (evt.TargetNetId != localId) return;

            var svc = ChatService.Instance;
            if (svc == null) return;

            svc.PostLocalMessage(ChatChannel.System, $"{evt.AbilityName} takes effect. ({evt.Duration:F0}s)");
        }

        private void OnEffectExpired(EffectExpiredEvent evt)
        {
            var localId = GetLocalNetId();
            if (evt.TargetNetId != localId) return;

            var svc = ChatService.Instance;
            if (svc == null) return;

            svc.PostLocalMessage(ChatChannel.System, $"{evt.AbilityName} has worn off.");
        }

        private void OnSystemMessage(SystemMessageEvent evt)
        {
            var svc = ChatService.Instance;
            if (svc == null) return;

            svc.PostLocalMessage(evt.Channel, evt.Text);
        }
    }
}
