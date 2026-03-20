using Empire2.Shared.Data;
using UnityEngine;

namespace Empire2.Shared.Utility
{
    public static class RarityColors
    {
        public static Color GetColor(ItemRarity rarity)
        {
            return rarity switch
            {
                ItemRarity.Common => Color.white,
                ItemRarity.Uncommon => new Color(0.12f, 1f, 0f),       // Green
                ItemRarity.Rare => new Color(0.25f, 0.5f, 1f),         // Blue
                ItemRarity.Epic => new Color(0.64f, 0.21f, 0.93f),     // Purple
                ItemRarity.Legendary => new Color(1f, 0.5f, 0f),       // Orange
                _ => Color.white
            };
        }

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
    }
}
