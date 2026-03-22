using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewMob", menuName = "Empire2/Mob Definition")]
    public class MobDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string mobName;
        public RaceType raceType;
        public ClassType classType;
        public int level = 1;

        [Header("Base Stats")]
        public CharacterStats baseStats;

        [Header("Resources (StatCalculator inputs)")]
        public int baseHP = 100;
        public int baseMana;
        public int baseEndurance = 100;
        public float hpPerLevel = 14f;
        public float manaPerLevel;
        public float endurancePerLevel = 5f;

        [Header("Combat")]
        public float attackSpeed = 2.5f;
        public float aggroRange = 15f;
        public float meleeRange = 3f;
        public float leashRange = 40f;

        [Header("Respawn")]
        public float respawnDelay = 30f;

        [Header("Loot")]
        public LootTable lootTable;

        [Header("Faction")]
        public int factionId; // 0 = no faction
        public int factionHit = 10; // Reputation lost when killed

        [Header("Visual")]
        public int modelIndex;  // Index into MobIdentity.modelPrefabs array

        [Header("Audio")]
        public AudioClip aggroSFX;
        public AudioClip attackSFX;
        public AudioClip deathSFX;
    }
}
