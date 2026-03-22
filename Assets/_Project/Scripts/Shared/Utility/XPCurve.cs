using System;

namespace Empire2.Shared.Utility
{
    public static class XPCurve
    {
        public static int XPRequiredForLevel(int level, float exponent = 2.1f)
        {
            return (int)Math.Round(100.0 * Math.Pow(level, exponent));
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
