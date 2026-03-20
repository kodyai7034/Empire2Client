using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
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
        public int startingZoneId; // References ZoneDefinition.zoneId

        [Header("Visuals")]
        public GameObject modelPrefab;
    }
}
