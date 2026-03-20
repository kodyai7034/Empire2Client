using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewAbility", menuName = "Empire2/Ability Definition")]
    public class AbilityDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string abilityName;
        [TextArea] public string description;

        [Header("Effect")]
        public EffectType effectType = EffectType.DirectDamage;
        public AbilityTargetType targetType = AbilityTargetType.Hostile;
        public int baseAmount;
        public ResistType damageType = ResistType.Magic;

        [Header("Cost")]
        public ResourceCostType costType = ResourceCostType.Mana;
        public int manaCost;
        public int enduranceCost;

        [Header("Timing")]
        public float castTime;
        public float cooldownDuration = 6f;

        [Header("Range")]
        public float range = 30f;

        [Header("Scaling")]
        public StatType scalingStat = StatType.Intelligence;
        public float scalingRatio = 1f;

        [Header("Duration Effects (DamageShield, DoT, HoT, Buff, Debuff)")]
        public float effectDuration;
        public float tickInterval;

        [Header("Stat Modifier (Buff/Debuff)")]
        public StatModifier statModifier;

        [Header("Visual & Audio")]
        public Sprite iconSprite;
        public GameObject castVFXPrefab;
        public GameObject impactVFXPrefab;
        public AudioClip castSFX;
        public AudioClip impactSFX;

        /// <summary>
        /// Returns the resource cost for this ability based on costType.
        /// </summary>
        public int GetResourceCost()
        {
            return costType switch
            {
                ResourceCostType.Mana => manaCost,
                ResourceCostType.Endurance => enduranceCost,
                _ => 0
            };
        }

        /// <summary>
        /// Whether this ability has a cast time (false = instant).
        /// </summary>
        public bool IsInstant => castTime <= 0f;

        /// <summary>
        /// Whether this ability applies a duration-based effect.
        /// </summary>
        public bool HasDurationEffect => effectDuration > 0f;
    }
}
