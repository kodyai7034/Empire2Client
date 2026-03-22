using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    public static class RarityColors
    {
        public static string GetColorHex(ItemRarity rarity)
        {
            return rarity switch
            {
                ItemRarity.Common => "#FFFFFF",
                ItemRarity.Uncommon => "#1EFF00",
                ItemRarity.Rare => "#4080FF",
                ItemRarity.Epic => "#A335EE",
                ItemRarity.Legendary => "#FF8000",
                _ => "#FFFFFF"
            };
        }

        /// <summary>
        /// Parse hex color to RGBA floats (0-1). Avoids UnityEngine.Color dependency in Shared.
        /// Returns (r, g, b, 1) for a #RRGGBB string.
        /// </summary>
        public static (float r, float g, float b, float a) GetColorRGBA(ItemRarity rarity)
        {
            string hex = GetColorHex(rarity);
            float r = ParseHexByte(hex, 1) / 255f;
            float g = ParseHexByte(hex, 3) / 255f;
            float b = ParseHexByte(hex, 5) / 255f;
            return (r, g, b, 1f);
        }

        private static int ParseHexByte(string hex, int offset)
        {
            int hi = HexVal(hex[offset]);
            int lo = HexVal(hex[offset + 1]);
            return hi * 16 + lo;
        }

        private static int HexVal(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'A' && c <= 'F') return c - 'A' + 10;
            if (c >= 'a' && c <= 'f') return c - 'a' + 10;
            return 0;
        }
    }
}
