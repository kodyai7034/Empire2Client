using UnityEngine;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "XPCurveConfig", menuName = "Empire2/XP Curve Config")]
    public class XPCurveConfig : ScriptableObject
    {
        [Tooltip("Formula: XP = baseMultiplier * level^exponent")]
        public float baseMultiplier = 100f;
        public float exponent = 2.1f;
        public int maxLevel = 50;

        public int XPRequiredForLevel(int level)
        {
            return Mathf.RoundToInt(baseMultiplier * Mathf.Pow(level, exponent));
        }
    }
}
