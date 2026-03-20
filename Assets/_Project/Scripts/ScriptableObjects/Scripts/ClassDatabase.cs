using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    /// <summary>
    /// Central registry of all ClassDefinition assets in the game.
    /// Single source of truth — any system that needs a ClassDefinition by ClassType queries this.
    /// One asset, one reference. Adding a new class = create ClassDefinition SO + add to this array.
    /// </summary>
    [CreateAssetMenu(fileName = "ClassDatabase", menuName = "Empire2/Class Database")]
    public class ClassDatabase : ScriptableObject
    {
        [Header("All class definitions (one per ClassType)")]
        public ClassDefinition[] classes;

        /// <summary>
        /// Look up a ClassDefinition by ClassType. Returns null if not found.
        /// </summary>
        public ClassDefinition GetClass(ClassType classType)
        {
            if (classes == null) return null;
            foreach (var cd in classes)
            {
                if (cd != null && cd.classType == classType)
                    return cd;
            }
            return null;
        }
    }
}
