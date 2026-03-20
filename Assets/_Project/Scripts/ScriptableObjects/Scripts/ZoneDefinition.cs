using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    /// <summary>
    /// Defines a game zone. Data-driven — new zones are created by making a new scene
    /// and a new ZoneDefinition asset. Zero code changes.
    /// </summary>
    [CreateAssetMenu(fileName = "NewZone", menuName = "Empire2/Zone Definition")]
    public class ZoneDefinition : ScriptableObject
    {
        [Header("Identity")]
        public int zoneId;
        public string zoneName;
        public string sceneName;

        [Header("Spawn")]
        public Vector3 spawnPoint;
        public float spawnRotation;

        [Header("Starting Zone")]
        public bool isStartingZone;
        public RaceType[] startingRaces;

        [Header("PvP")]
        public bool isPvPEnabled; // If true, hostile abilities can target players in this zone

        [Header("Audio")]
        public AudioClip ambientMusic;
    }
}
