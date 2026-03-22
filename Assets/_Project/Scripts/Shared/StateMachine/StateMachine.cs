using System;
using System.Collections.Generic;
using Empire2.Shared.Data;

namespace Empire2.Shared.StateMachine
{
    /// <summary>
    /// Generic finite state machine for any enum-based state type.
    /// Manages states, legal transitions, per-state action permissions,
    /// and entry/exit callbacks. Pure C# — no Unity dependency.
    ///
    /// Usage:
    ///   var sm = new StateMachine&lt;EntityState&gt;(EntityState.Idle);
    ///   sm.AddTransition(EntityState.Idle, EntityState.Moving);
    ///   sm.SetActionPermissions(EntityState.Idle, EntityAction.Move, EntityAction.Attack);
    ///   sm.OnEnter(EntityState.Moving, (old, cur) =&gt; Debug.Log("started moving"));
    ///   sm.TryTransition(EntityState.Moving); // returns true, fires callbacks
    ///   sm.CanPerformAction(EntityAction.Move); // checks current state's permissions
    /// </summary>
    public class StateMachine<TState> where TState : Enum
    {
        public TState CurrentState { get; private set; }

        /// <summary>Callback for logging errors in callbacks (set by host, e.g. Debug.LogException).</summary>
        public Action<Exception> OnCallbackError { get; set; }

        private readonly Dictionary<TState, HashSet<TState>> transitions = new();
        private readonly Dictionary<TState, HashSet<EntityAction>> actionPermissions = new();
        private readonly Dictionary<TState, Action<TState, TState>> enterCallbacks = new();
        private readonly Dictionary<TState, Action<TState, TState>> exitCallbacks = new();

        private bool isTransitioning;
        private readonly Queue<TState> pendingTransitions = new();

        public StateMachine(TState initialState)
        {
            CurrentState = initialState;
        }

        // ── Configuration ───────────────────────────────────────

        /// <summary>Add a legal transition from one state to another.</summary>
        public void AddTransition(TState from, TState to)
        {
            if (!transitions.TryGetValue(from, out var set))
            {
                set = new HashSet<TState>();
                transitions[from] = set;
            }
            set.Add(to);
        }

        /// <summary>Set which actions are allowed in a given state.</summary>
        public void SetActionPermissions(TState state, params EntityAction[] actions)
        {
            actionPermissions[state] = new HashSet<EntityAction>(actions);
        }

        /// <summary>Register a callback that fires when entering a state. Receives (oldState, newState).</summary>
        public void OnEnter(TState state, Action<TState, TState> callback)
        {
            if (enterCallbacks.TryGetValue(state, out var existing))
                enterCallbacks[state] = existing + callback;
            else
                enterCallbacks[state] = callback;
        }

        /// <summary>Register a parameterless enter callback (convenience overload).</summary>
        public void OnEnter(TState state, Action callback)
        {
            OnEnter(state, (_, __) => callback());
        }

        /// <summary>Register a callback that fires when exiting a state. Receives (oldState, newState).</summary>
        public void OnExit(TState state, Action<TState, TState> callback)
        {
            if (exitCallbacks.TryGetValue(state, out var existing))
                exitCallbacks[state] = existing + callback;
            else
                exitCallbacks[state] = callback;
        }

        /// <summary>Register a parameterless exit callback (convenience overload).</summary>
        public void OnExit(TState state, Action callback)
        {
            OnExit(state, (_, __) => callback());
        }

        // ── Runtime ─────────────────────────────────────────────

        /// <summary>
        /// Attempt to transition to a new state. Returns true if the transition
        /// was legal and executed. Returns false if the transition is not allowed
        /// or if transitioning to the current state (no-op).
        /// </summary>
        public bool TryTransition(TState newState)
        {
            // Transition to same state is a no-op
            if (EqualityComparer<TState>.Default.Equals(CurrentState, newState))
                return false;

            // Queue if we're already mid-transition (re-entrant from callback)
            if (isTransitioning)
            {
                pendingTransitions.Enqueue(newState);
                return true; // Queued, will be attempted after current transition
            }

            // Check if transition is legal
            if (!transitions.TryGetValue(CurrentState, out var allowed) || !allowed.Contains(newState))
                return false;

            ExecuteTransition(newState);
            ProcessPendingTransitions();
            return true;
        }

        /// <summary>
        /// Check if an action is permitted in the current state.
        /// Does not trigger any transition.
        /// </summary>
        public bool CanPerformAction(EntityAction action)
        {
            if (actionPermissions.TryGetValue(CurrentState, out var allowed))
                return allowed.Contains(action);
            return false; // No permissions defined = nothing allowed
        }

        /// <summary>
        /// Force-set the state without checking transitions.
        /// Use for initialization and respawn. Fires OnEnter but not OnExit.
        /// </summary>
        public void ForceState(TState state)
        {
            var oldState = CurrentState;
            CurrentState = state;

            // Guard re-entrancy same as ExecuteTransition
            isTransitioning = true;
            try
            {
                InvokeCallback(enterCallbacks, state, oldState, state);
            }
            finally
            {
                isTransitioning = false;
            }
            ProcessPendingTransitions();
        }

        // ── Internal ────────────────────────────────────────────

        private void ExecuteTransition(TState newState)
        {
            isTransitioning = true;
            var oldState = CurrentState;

            try
            {
                // Exit old state
                InvokeCallback(exitCallbacks, oldState, oldState, newState);

                CurrentState = newState;

                // Enter new state
                InvokeCallback(enterCallbacks, newState, oldState, newState);
            }
            finally
            {
                // Always clear transitioning flag — prevents permanent deadlock on exception
                isTransitioning = false;
            }
        }

        private void InvokeCallback(Dictionary<TState, Action<TState, TState>> callbacks,
            TState key, TState oldState, TState newState)
        {
            if (!callbacks.TryGetValue(key, out var callback)) return;

            try
            {
                callback(oldState, newState);
            }
            catch (Exception ex)
            {
                OnCallbackError?.Invoke(ex);
            }
        }

        private void ProcessPendingTransitions()
        {
            while (pendingTransitions.Count > 0)
            {
                var pending = pendingTransitions.Dequeue();
                // Re-validate against current state (may have changed)
                if (!EqualityComparer<TState>.Default.Equals(CurrentState, pending) &&
                    transitions.TryGetValue(CurrentState, out var allowed) &&
                    allowed.Contains(pending))
                {
                    ExecuteTransition(pending);
                }
            }
        }
    }
}
