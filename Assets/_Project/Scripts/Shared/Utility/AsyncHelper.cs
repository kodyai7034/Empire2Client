using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Helper for safely running async operations from void callbacks (Mirror handlers, Unity events).
    /// Catches and logs exceptions that would otherwise be swallowed by async void.
    /// </summary>
    public static class AsyncHelper
    {
        /// <summary>
        /// Run an async operation safely. Catches and logs any exception.
        /// Use this in Mirror message handlers and other async void contexts.
        /// </summary>
        public static async void RunSafe(Func<Task> operation, string context)
        {
            try
            {
                await operation();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{context}] Async operation failed: {ex}");
            }
        }
    }
}
