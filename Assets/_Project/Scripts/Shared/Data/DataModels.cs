using System;

namespace Empire2.Shared.Data
{
    // AccountData removed — auth is handled by Supabase Auth (HTTPS + JWT).
    // The game server only knows account UUIDs extracted from JWT tokens.

    [Serializable]
    public struct CharacterPosition
    {
        public float PosX, PosY, PosZ;
        public float RotationY;
        public int ZoneId;

        // Bind point (respawn location). Defaults to (0,0,0) = use race spawn.
        public float BindX, BindY, BindZ;
        public int BindZoneId;
    }

    /// <summary>
    /// Database record for a persisted player corpse.
    /// Player corpses survive server restarts; mob corpses do not.
    /// </summary>
    public class CorpseRecord
    {
        public int Id;
        public int CharacterId;
        public string AccountUuid;
        public string CharacterName;
        public string InventoryJson;
        public string EquipmentJson;
        public float PosX, PosY, PosZ;
        public int ZoneId;
        public string CreatedAt;  // ISO 8601 timestamp
        public string DecayAt;    // ISO 8601 timestamp
        public bool IsRecovered;
    }

    [Serializable]
    public struct CharacterResists
    {
        public int Magic, Fire, Cold, Poison, Disease;
    }

    [Serializable]
    public struct CharacterResources
    {
        public int MaxHP, CurrentHP;
        public int MaxMana, CurrentMana;
        public int MaxEndurance, CurrentEndurance;
    }

    public class CharacterData
    {
        public int Id;
        public string AccountUuid;
        public string Name;
        public RaceType Race;
        public ClassType Class;
        public int Level = 1;
        public int Experience;

        public CharacterStats Stats;
        public CharacterResources Resources;
        public CharacterResists Resists;
        public CharacterPosition Position;

        public int Gold = 100; // Starting gold for new characters

        // Inventory, Equipment, Quests, Factions (JSON serialized for Supabase)
        public string InventoryJson = "[]";
        public string EquipmentJson = "{}";
        public string QuestJson = "{}";
        public string FactionJson = "{}";
        public string CraftingJson = "{}";

        /// <summary>
        /// Creates a deep copy for safe async persistence.
        /// All fields are value types or immutable strings, so field-wise copy is sufficient.
        /// </summary>
        public CharacterData Snapshot()
        {
            return new CharacterData
            {
                Id = Id,
                AccountUuid = AccountUuid,
                Name = Name,
                Race = Race,
                Class = Class,
                Level = Level,
                Experience = Experience,
                Stats = Stats,
                Resources = Resources,
                Resists = Resists,
                Position = Position, // BindPoint fields are inside Position (value type copy)
                Gold = Gold,
                InventoryJson = InventoryJson,
                EquipmentJson = EquipmentJson,
                QuestJson = QuestJson,
                FactionJson = FactionJson,
                CraftingJson = CraftingJson
            };
        }
    }
}
