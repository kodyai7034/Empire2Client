using System;
using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [Serializable]
    public struct RaceDefaultStanding
    {
        public RaceType race;
        public int defaultStanding;
    }

    /// <summary>
    /// Defines a faction. Data-driven — new factions created by making a new asset.
    /// </summary>
    [CreateAssetMenu(fileName = "NewFaction", menuName = "Empire2/Faction Definition")]
    public class FactionDefinition : ScriptableObject
    {
        [Header("Identity")]
        public int factionId;
        public string factionName;

        [Header("Default Standings Per Race")]
        public RaceDefaultStanding[] raceDefaults;

        [Header("Vendor Gating")]
        public ReputationLevel minimumVendorReputation = ReputationLevel.Amiable;

        /// <summary>Get the default standing for a race. Returns 0 (Indifferent) if not specified.</summary>
        public int GetDefaultStanding(RaceType race)
        {
            if (raceDefaults == null) return 0;
            foreach (var rd in raceDefaults)
            {
                if (rd.race == race) return rd.defaultStanding;
            }
            return 0;
        }
    }
}
