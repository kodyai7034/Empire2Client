using UnityEngine;

namespace Empire2.Shared.Utility
{
    public static class XPCurve
    {
        public static int XPRequiredForLevel(int level, float exponent = 2.1f)
        {
            return Mathf.RoundToInt(100f * Mathf.Pow(level, exponent));
        }

        public static int TotalXPForLevel(int level, float exponent = 2.1f)
        {
            int total = 0;
            for (int i = 1; i < level; i++)
                total += XPRequiredForLevel(i, exponent);
            return total;
        }
    }
}
