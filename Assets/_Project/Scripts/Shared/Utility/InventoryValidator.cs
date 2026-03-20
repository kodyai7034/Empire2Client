using System;
using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    public static class InventoryValidator
    {
        /// <summary>
        /// Check if a character meets the requirements to equip an item.
        /// Returns null if valid, or an error message string if invalid.
        /// </summary>
        public static string CanEquip(
            int playerLevel, RaceType playerRace, ClassType playerClass,
            int requiredLevel, RaceType[] allowedRaces, ClassType[] allowedClasses,
            EquipSlot equipSlot)
        {
            if (equipSlot == EquipSlot.None)
                return "This item cannot be equipped.";

            if (requiredLevel > 0 && playerLevel < requiredLevel)
                return $"Requires level {requiredLevel}.";

            if (allowedRaces != null && allowedRaces.Length > 0)
            {
                bool raceAllowed = false;
                for (int i = 0; i < allowedRaces.Length; i++)
                {
                    if (allowedRaces[i] == playerRace)
                    {
                        raceAllowed = true;
                        break;
                    }
                }
                if (!raceAllowed)
                    return "Your race cannot use this item.";
            }

            if (allowedClasses != null && allowedClasses.Length > 0)
            {
                bool classAllowed = false;
                for (int i = 0; i < allowedClasses.Length; i++)
                {
                    if (allowedClasses[i] == playerClass)
                    {
                        classAllowed = true;
                        break;
                    }
                }
                if (!classAllowed)
                    return "Your class cannot use this item.";
            }

            return null;
        }

        /// <summary>
        /// For paired slots (Ring, Ear, Wrist), find the best slot to equip into.
        /// Returns the first empty paired slot, or the first slot if both occupied.
        /// </summary>
        public static EquipSlot FindBestSlot(EquipSlot itemSlot, int[] equippedItems)
        {
            // Get paired slots
            var (slot1, slot2) = GetPairedSlots(itemSlot);
            if (slot2 == EquipSlot.None)
                return slot1; // Not a paired slot

            bool slot1Empty = equippedItems[(int)slot1] < 0;
            bool slot2Empty = equippedItems[(int)slot2] < 0;

            if (slot1Empty) return slot1;
            if (slot2Empty) return slot2;
            return slot1; // Both full, default to slot1 (swap)
        }

        /// <summary>
        /// Returns the pair of slots for paired equipment, or (slot, None) for non-paired.
        /// </summary>
        public static (EquipSlot, EquipSlot) GetPairedSlots(EquipSlot slot)
        {
            return slot switch
            {
                EquipSlot.Ring1 or EquipSlot.Ring2 => (EquipSlot.Ring1, EquipSlot.Ring2),
                EquipSlot.Ear1 or EquipSlot.Ear2 => (EquipSlot.Ear1, EquipSlot.Ear2),
                EquipSlot.Wrist1 or EquipSlot.Wrist2 => (EquipSlot.Wrist1, EquipSlot.Wrist2),
                _ => (slot, EquipSlot.None)
            };
        }
    }
}
