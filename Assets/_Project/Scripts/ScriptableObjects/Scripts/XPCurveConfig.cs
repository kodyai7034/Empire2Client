using UnityEngine;
using Empire2.Shared.Utility;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "XPCurveConfig", menuName = "Empire2/XP Curve Config")]
    public class XPCurveConfig : ScriptableObject
    {
        [Tooltip("Formula: XP = baseMultiplier * level^exponent")]
        public float baseMultiplier = 100f;
        public float exponent = 2.1f;
        public int maxLevel = 50;

        /// <summary>Delegates to Shared XPCurve utility — single source of truth for the formula.</summary>
        public int XPRequiredForLevel(int level)
        {
            return XPCurve.XPRequiredForLevel(level, exponent);
        }
    }
}
