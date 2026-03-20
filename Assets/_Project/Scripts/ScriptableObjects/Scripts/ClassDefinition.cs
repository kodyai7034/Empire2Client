using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewClass", menuName = "Empire2/Class Definition")]
    public class ClassDefinition : ScriptableObject
    {
        public ClassType classType;
        public string displayName;
        [TextArea] public string description;

        [Header("Per-Level Gains")]
        public float hpPerLevel = 10f;
        public float manaPerLevel = 0f;
        public float endurancePerLevel = 5f;

        [Header("Combat")]
        public float attackSpeed = 3f;

        [Header("Class Properties")]
        public bool usesMana;
        public StatType[] primaryStats;

        [Header("Starting Abilities")]
        public AbilityDefinition[] startingAbilities;
    }
}
