using UnityEngine;

namespace Empire2.ScriptableObjects
{
    /// <summary>
    /// Configuration for a Soulbinder NPC — a stationary bind-point NPC
    /// that players interact with to set their respawn location.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSoulbinder", menuName = "Empire2/Soulbinder Definition")]
    public class SoulbinderDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string npcName = "Soulbinder";

        [Header("Bind Location")]
        [Tooltip("Position where players are bound. May differ from the NPC's world position.")]
        public Vector3 bindPosition;

        [Tooltip("Zone ID where this soulbinder binds players.")]
        public int bindZoneId;
    }
}
