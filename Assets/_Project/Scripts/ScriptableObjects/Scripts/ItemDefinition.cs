using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Empire2/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        [Header("Identity")]
        public int itemId;
        public string itemName;
        [TextArea(2, 4)]
        public string description;
        public Sprite icon;

        [Header("Classification")]
        public ItemType itemType;
        public ItemRarity rarity;
        public float weight;
        public int maxStackSize = 1;

        [Header("Equipment")]
        public EquipSlot equipSlot = EquipSlot.None;
        public CharacterStats statBonuses;
        public int requiredLevel;
        public RaceType[] allowedRaces;
        public ClassType[] allowedClasses;

        [Header("Economy")]
        public int buyPrice;
        public int sellPrice; // 0 = auto-calculate as 25% of buyPrice

        [Header("Weapon")]
        public bool isRanged;
        public float weaponRange = 3f;
        public float weaponAttackSpeed;
        public int weaponDamageBonus;

        [Header("Consumable")]
        public ConsumableEffect consumeEffect;

        /// <summary>Effective sell price: explicit value or 25% of buy price.</summary>
        public int GetSellPrice() => sellPrice > 0 ? sellPrice : buyPrice / 4;

        /// <summary>Whether this item can be sold to a vendor.</summary>
        public bool IsSellable => buyPrice > 0;
    }
}
