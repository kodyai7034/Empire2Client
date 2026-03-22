using System;
using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    /// <summary>
    /// Maps class archetypes to armor-variant model prefabs.
    /// Warriors get plate, casters get robes, rogues get leather, etc.
    /// </summary>
    [Serializable]
    public struct ClassModelOverride
    {
        public ClassType classType;
        public GameObject modelPrefab;
    }

    [CreateAssetMenu(fileName = "NewRace", menuName = "Empire2/Race Definition")]
    public class RaceDefinition : ScriptableObject
    {
        public RaceType raceType;
        public string displayName;
        [TextArea] public string description;

        [Header("Base Stats")]
        public CharacterStats baseStats;

        [Header("Base Resources")]
        public int baseHP;
        public int baseMana;
        public int baseEndurance;

        [Header("Base Resists")]
        public int magicResist;
        public int fireResist;
        public int coldResist;
        public int poisonResist;
        public int diseaseResist;

        [Header("Character Creation")]
        public int bonusStatPoints = 30;

        [Header("Spawn")]
        public Vector3 spawnPosition;
        public float spawnRotationY;
        public int startingZoneId;

        [Header("Visuals")]
        [Tooltip("Default model (used when no class override matches)")]
        public GameObject modelPrefab;

        [Tooltip("Class-specific model overrides. Warriors get plate, casters get robes, etc.")]
        public ClassModelOverride[] classModelOverrides;

        /// <summary>
        /// Get the model prefab for a specific class. Falls back to default modelPrefab.
        /// </summary>
        public GameObject GetModelForClass(ClassType classType)
        {
            if (classModelOverrides != null)
            {
                foreach (var entry in classModelOverrides)
                {
                    if (entry.classType == classType && entry.modelPrefab != null)
                        return entry.modelPrefab;
                }
            }
            return modelPrefab;
        }
    }
}
