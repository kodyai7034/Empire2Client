using System;
using System.Collections.Generic;
using UnityEngine;

namespace Empire2.Shared.Events
{
    /// <summary>
    /// Typed, struct-based event bus for decoupled communication between game systems.
    ///
    /// Usage:
    ///   EventBus.Subscribe&lt;EntityDamagedEvent&gt;(OnDamage);
    ///   EventBus.Publish(new EntityDamagedEvent { ... });
    ///   EventBus.Unsubscribe&lt;EntityDamagedEvent&gt;(OnDamage);
    ///
    /// Design:
    ///   - Static class, no MonoBehaviour dependency, no initialization required
    ///   - Events are structs (value types, zero heap allocation per publish)
    ///   - Type-keyed dictionary for O(1) subscriber lookup
    ///   - Exception in one subscriber doesn't prevent delivery to others
    ///   - Subscribe/Unsubscribe during dispatch is deferred (no collection modification)
    ///   - Publish during dispatch is queued (no recursion)
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> subscribers = new();

        // Deferred operations during dispatch
        private static readonly List<(Type type, Delegate handler, bool isAdd)> pendingOps = new();
        private static readonly Queue<Action> pendingPublishes = new();
        private static bool isDispatching;

        // ── Subscribe ───────────────────────────────────────────

        public static void Subscribe<T>(Action<T> handler) where T : struct
        {
            if (isDispatching)
            {
                pendingOps.Add((typeof(T), handler, true));
                return;
            }

            var type = typeof(T);
            if (!subscribers.TryGetValue(type, out var list))
            {
                list = new List<Delegate>();
                subscribers[type] = list;
            }
            list.Add(handler);
        }

        // ── Unsubscribe ─────────────────────────────────────────

        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (isDispatching)
            {
                pendingOps.Add((typeof(T), handler, false));
                return;
            }

            var type = typeof(T);
            if (subscribers.TryGetValue(type, out var list))
                list.Remove(handler);
        }

        // ── Publish ─────────────────────────────────────────────

        public static void Publish<T>(T evt) where T : struct
        {
            if (isDispatching)
            {
                // Queue nested publishes to prevent recursion
                pendingPublishes.Enqueue(() => DispatchEvent(evt));
                return;
            }

            DispatchEvent(evt);
            ProcessPendingOperations();
        }

        // ── Clear ───────────────────────────────────────────────

        /// <summary>
        /// Removes all subscribers for all event types. Use for cleanup between scenes or tests.
        /// </summary>
        public static void Clear()
        {
            if (isDispatching)
            {
                // Defer clear until dispatch completes — prevents IndexOutOfRange during iteration
                pendingOps.Clear();
                pendingPublishes.Clear();
                pendingPublishes.Enqueue(() =>
                {
                    subscribers.Clear();
                    pendingOps.Clear();
                    pendingPublishes.Clear();
                });
                return;
            }

            subscribers.Clear();
            pendingOps.Clear();
            pendingPublishes.Clear();
            isDispatching = false;
        }

        // ── Internal dispatch ───────────────────────────────────

        private static void DispatchEvent<T>(T evt) where T : struct
        {
            var type = typeof(T);
            if (!subscribers.TryGetValue(type, out var list) || list.Count == 0)
                return;

            isDispatching = true;
            try
            {
                // Iterate by index over a snapshot count to avoid issues if
                // the list is modified by deferred ops between dispatches
                int count = list.Count;
                for (int i = 0; i < count; i++)
                {
                    try
                    {
                        ((Action<T>)list[i]).Invoke(evt);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogException(ex);
                    }
                }
            }
            finally
            {
                isDispatching = false;
            }
        }

        private static void ProcessPendingOperations()
        {
            // Apply deferred subscribe/unsubscribe
            if (pendingOps.Count > 0)
            {
                foreach (var (type, handler, isAdd) in pendingOps)
                {
                    if (isAdd)
                    {
                        if (!subscribers.TryGetValue(type, out var list))
                        {
                            list = new List<Delegate>();
                            subscribers[type] = list;
                        }
                        list.Add(handler);
                    }
                    else
                    {
                        if (subscribers.TryGetValue(type, out var list))
                            list.Remove(handler);
                    }
                }
                pendingOps.Clear();
            }

            // Process queued nested publishes
            while (pendingPublishes.Count > 0)
            {
                var action = pendingPublishes.Dequeue();
                action();
                // Process any ops that the nested publish may have generated
                if (pendingOps.Count > 0)
                {
                    foreach (var (type, handler, isAdd) in pendingOps)
                    {
                        if (isAdd)
                        {
                            if (!subscribers.TryGetValue(type, out var list))
                            {
                                list = new List<Delegate>();
                                subscribers[type] = list;
                            }
                            list.Add(handler);
                        }
                        else
                        {
                            if (subscribers.TryGetValue(type, out var list))
                                list.Remove(handler);
                        }
                    }
                    pendingOps.Clear();
                }
            }
        }
    }
}
