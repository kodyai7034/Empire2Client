using UnityEngine;

namespace Empire2.ScriptableObjects
{
    /// <summary>
    /// Central registry of all AbilityDefinition assets in the game.
    /// Both server and client reference the same instance — ability data exists on both sides.
    /// Server syncs ability indices (not full definitions) to clients.
    /// Clients resolve indices locally via this database.
    ///
    /// This follows the EQ/WoW/GAS pattern: shared spell database, sync references not data.
    /// Adding a new ability = create AbilityDefinition SO + add to this database array.
    /// </summary>
    [CreateAssetMenu(fileName = "AbilityDatabase", menuName = "Empire2/Ability Database")]
    public class AbilityDatabase : ScriptableObject
    {
        [Header("All abilities in the game (order = index for network sync)")]
        public AbilityDefinition[] abilities;

        /// <summary>
        /// Look up an ability by its database index. Returns null if out of range.
        /// </summary>
        public AbilityDefinition GetAbility(int index)
        {
            if (abilities == null || index < 0 || index >= abilities.Length)
                return null;
            return abilities[index];
        }

        /// <summary>
        /// Find the database index for an AbilityDefinition. Returns -1 if not found.
        /// </summary>
        public int GetIndex(AbilityDefinition ability)
        {
            if (abilities == null || ability == null) return -1;
            for (int i = 0; i < abilities.Length; i++)
            {
                if (abilities[i] == ability)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Total number of abilities in the database.
        /// </summary>
        public int Count => abilities != null ? abilities.Length : 0;
    }
}
