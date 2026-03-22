using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.StateMachine;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// NetworkBehaviour wrapper for the StateMachine framework.
    /// Runs the state machine on the server, syncs current state to clients via SyncVar.
    /// Publishes StateChangedEvent through EventBus on every transition.
    /// </summary>
    public class EntityStateMachine : NetworkBehaviour
    {
        [SyncVar] private int syncState;

        private StateMachine<EntityState> stateMachine;

        /// <summary>Current state as EntityState enum. Readable on both server and client.</summary>
        public EntityState CurrentState => (EntityState)syncState;

        /// <summary>
        /// Initialize with a player state machine configuration.
        /// Call from server after spawning the entity.
        /// </summary>
        [Server]
        public void InitializePlayer()
        {
            stateMachine = StateConfig.CreatePlayerStateMachine();
            stateMachine.OnCallbackError = ex => Debug.LogException(ex);
            WireEventCallbacks();
            syncState = (int)stateMachine.CurrentState;
        }

        /// <summary>
        /// Attempt a state transition. Server-only.
        /// Returns true if the transition was legal and executed.
        /// </summary>
        [Server]
        public bool TryTransition(EntityState newState)
        {
            if (stateMachine == null) return false;

            bool result = stateMachine.TryTransition(newState);
            if (result)
                syncState = (int)stateMachine.CurrentState;
            return result;
        }

        /// <summary>
        /// Check if an action is permitted in the current state. Server-only.
        /// </summary>
        [Server]
        public bool CanPerformAction(EntityAction action)
        {
            return stateMachine != null && stateMachine.CanPerformAction(action);
        }

        /// <summary>
        /// Force-set the state without validation (for respawn/initialization). Server-only.
        /// </summary>
        [Server]
        public void ForceState(EntityState state)
        {
            if (stateMachine == null) return;
            stateMachine.ForceState(state);
            syncState = (int)stateMachine.CurrentState;
        }

        private void WireEventCallbacks()
        {
            // When entering Dead state, auto-clear this player's target
            stateMachine.OnEnter(EntityState.Dead, () =>
            {
                var targeting = GetComponent<PlayerTargeting>();
                if (targeting != null)
                    targeting.ServerClearTarget();

                // Interrupt any active spell cast
                var abilities = GetComponent<PlayerAbilities>();
                if (abilities != null)
                    abilities.InterruptCast();

                // Clear all active effects
                var effects = GetComponent<EntityEffects>();
                if (effects != null)
                    effects.ClearAllEffects();
            });

            // When entering Stunned state, interrupt casting
            stateMachine.OnEnter(EntityState.Stunned, () =>
            {
                var abilities = GetComponent<PlayerAbilities>();
                if (abilities != null)
                    abilities.InterruptCast();
            });

            // Publish StateChangedEvent for every state transition
            // Uses (oldState, newState) callback params — correct even for queued transitions
            var states = System.Enum.GetValues(typeof(EntityState));
            foreach (EntityState state in states)
            {
                var capturedState = state;
                stateMachine.OnEnter(state, (oldState, newState) =>
                {
                    EventBus.Publish(new StateChangedEvent(
                        entityNetId: netId,
                        oldState: (int)oldState,
                        newState: (int)capturedState
                    ));
                });
            }
        }
    }
}
