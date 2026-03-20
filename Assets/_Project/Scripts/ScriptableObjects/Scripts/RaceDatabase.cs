using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    /// <summary>
    /// Central registry of all RaceDefinition assets in the game.
    /// Same pattern as ClassDatabase. Queries by RaceType.
    /// </summary>
    [CreateAssetMenu(fileName = "RaceDatabase", menuName = "Empire2/Race Database")]
    public class RaceDatabase : ScriptableObject
    {
        [Header("All race definitions (one per RaceType)")]
        public RaceDefinition[] races;

        public RaceDefinition GetRace(RaceType raceType)
        {
            if (races == null) return null;
            foreach (var rd in races)
            {
                if (rd != null && rd.raceType == raceType)
                    return rd;
            }
            return null;
        }
    }
}
