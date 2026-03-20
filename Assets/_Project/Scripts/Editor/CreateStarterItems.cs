#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;

namespace Empire2.Editor
{
    /// <summary>
    /// Editor utility to create starter item definitions, loot tables, and ItemDatabase.
    /// Run via menu: Empire2 > Create Starter Items.
    /// </summary>
    public static class CreateStarterItems
    {
        [MenuItem("Empire2/Create Starter Items")]
        public static void CreateAll()
        {
            EnsureDirectories();

            var items = new ItemDefinition[]
            {
                CreateItem(0, "Bone Chips", ItemType.Misc, ItemRarity.Common, "Fragments of bone.", 0.1f, 20),
                CreateItem(1, "Spider Silk", ItemType.Misc, ItemRarity.Common, "Fine threads of spider silk.", 0.1f, 20),
                CreateItem(2, "Rusty Sword", ItemType.Weapon, ItemRarity.Common, "A dull, rusty blade.", 3.5f, 1,
                    EquipSlot.Primary, stats: new CharacterStats { strength = 2 }),
                CreateItem(3, "Leather Cap", ItemType.Armor, ItemRarity.Common, "A simple leather cap.", 0.5f, 1,
                    EquipSlot.Head, stats: new CharacterStats { stamina = 1 }),
                CreateItem(4, "Cloth Tunic", ItemType.Armor, ItemRarity.Common, "A basic cloth tunic.", 1.0f, 1,
                    EquipSlot.Chest, stats: new CharacterStats { stamina = 2 }),
                CreateItem(5, "Minor Healing Potion", ItemType.Consumable, ItemRarity.Common, "Restores a small amount of health.", 0.3f, 20,
                    consumeEffect: new ConsumableEffect { effectType = ConsumableEffectType.HealHP, amount = 25 }),
                CreateItem(6, "Minor Mana Potion", ItemType.Consumable, ItemRarity.Common, "Restores a small amount of mana.", 0.3f, 20,
                    consumeEffect: new ConsumableEffect { effectType = ConsumableEffectType.RestoreMana, amount = 25 }),
                CreateItem(7, "Iron Short Sword", ItemType.Weapon, ItemRarity.Uncommon, "A well-forged short sword.", 2.8f, 1,
                    EquipSlot.Primary, stats: new CharacterStats { strength = 5, dexterity = 2 }),
                CreateItem(8, "Studded Leather Boots", ItemType.Armor, ItemRarity.Uncommon, "Reinforced leather boots.", 1.5f, 1,
                    EquipSlot.Feet, stats: new CharacterStats { agility = 3, stamina = 2 }),
                CreateItem(9, "Bronze Ring", ItemType.Armor, ItemRarity.Uncommon, "A simple bronze ring.", 0.1f, 1,
                    EquipSlot.Ring1, stats: new CharacterStats { wisdom = 2 }),
                CreateItem(10, "Steel Longsword", ItemType.Weapon, ItemRarity.Rare, "A finely crafted steel longsword.", 4.0f, 1,
                    EquipSlot.Primary, stats: new CharacterStats { strength = 10, dexterity = 5 }, requiredLevel: 5),
                CreateItem(11, "Chainmail Chest", ItemType.Armor, ItemRarity.Rare, "Heavy chain links protect the torso.", 8.0f, 1,
                    EquipSlot.Chest, stats: new CharacterStats { stamina = 8, strength = 3 }, requiredLevel: 5,
                    allowedClasses: new[] { ClassType.Warrior, ClassType.Paladin, ClassType.ShadowKnight, ClassType.Ranger, ClassType.Cleric, ClassType.Bard }),
                CreateItem(12, "Wooden Shield", ItemType.Shield, ItemRarity.Common, "A round wooden shield.", 3.0f, 1,
                    EquipSlot.Secondary, stats: new CharacterStats { stamina = 3 }),
            };

            // Save all items
            for (int i = 0; i < items.Length; i++)
            {
                items[i].itemId = i;
                AssetDatabase.CreateAsset(items[i], $"Assets/_Project/ScriptableObjects/Definitions/Items/{items[i].itemName.Replace(" ", "")}.asset");
            }

            // Create ItemDatabase
            var database = ScriptableObject.CreateInstance<ItemDatabase>();
            database.items = items;
            AssetDatabase.CreateAsset(database, "Assets/_Project/ScriptableObjects/ItemDatabase.asset");

            // Create loot tables
            CreateLootTables(items);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[CreateStarterItems] Created {items.Length} items, ItemDatabase, and loot tables.");
        }

        private static void CreateLootTables(ItemDefinition[] items)
        {
            // Common mob loot (Goblins)
            var commonTable = ScriptableObject.CreateInstance<LootTable>();
            commonTable.entries = new[]
            {
                new LootTableEntry { itemId = 0, dropChance = 0.8f, minCount = 1, maxCount = 3 },  // Bone Chips
                new LootTableEntry { itemId = 1, dropChance = 0.5f, minCount = 1, maxCount = 2 },  // Spider Silk
                new LootTableEntry { itemId = 2, dropChance = 0.15f, minCount = 1, maxCount = 1 }, // Rusty Sword
                new LootTableEntry { itemId = 3, dropChance = 0.1f, minCount = 1, maxCount = 1 },  // Leather Cap
                new LootTableEntry { itemId = 5, dropChance = 0.2f, minCount = 1, maxCount = 2 },  // Minor HP Pot
            };
            AssetDatabase.CreateAsset(commonTable, "Assets/_Project/ScriptableObjects/Definitions/LootTables/CommonMobLoot.asset");

            // Better mob loot (Orcs)
            var uncommonTable = ScriptableObject.CreateInstance<LootTable>();
            uncommonTable.entries = new[]
            {
                new LootTableEntry { itemId = 0, dropChance = 0.5f, minCount = 2, maxCount = 5 },  // Bone Chips
                new LootTableEntry { itemId = 4, dropChance = 0.15f, minCount = 1, maxCount = 1 }, // Cloth Tunic
                new LootTableEntry { itemId = 7, dropChance = 0.08f, minCount = 1, maxCount = 1 }, // Iron Short Sword
                new LootTableEntry { itemId = 8, dropChance = 0.08f, minCount = 1, maxCount = 1 }, // Studded Boots
                new LootTableEntry { itemId = 5, dropChance = 0.3f, minCount = 1, maxCount = 3 },  // Minor HP Pot
                new LootTableEntry { itemId = 6, dropChance = 0.2f, minCount = 1, maxCount = 2 },  // Minor Mana Pot
            };
            AssetDatabase.CreateAsset(uncommonTable, "Assets/_Project/ScriptableObjects/Definitions/LootTables/UncommonMobLoot.asset");

            // Rare mob loot (Undead)
            var rareTable = ScriptableObject.CreateInstance<LootTable>();
            rareTable.entries = new[]
            {
                new LootTableEntry { itemId = 0, dropChance = 1.0f, minCount = 3, maxCount = 8 },  // Bone Chips (guaranteed)
                new LootTableEntry { itemId = 9, dropChance = 0.1f, minCount = 1, maxCount = 1 },  // Bronze Ring
                new LootTableEntry { itemId = 10, dropChance = 0.03f, minCount = 1, maxCount = 1 }, // Steel Longsword
                new LootTableEntry { itemId = 11, dropChance = 0.03f, minCount = 1, maxCount = 1 }, // Chainmail Chest
                new LootTableEntry { itemId = 12, dropChance = 0.12f, minCount = 1, maxCount = 1 }, // Wooden Shield
                new LootTableEntry { itemId = 5, dropChance = 0.4f, minCount = 1, maxCount = 5 },   // Minor HP Pot
            };
            AssetDatabase.CreateAsset(rareTable, "Assets/_Project/ScriptableObjects/Definitions/LootTables/RareMobLoot.asset");
        }

        private static ItemDefinition CreateItem(int id, string name, ItemType type, ItemRarity rarity,
            string description, float weight, int maxStack,
            EquipSlot slot = EquipSlot.None, CharacterStats stats = default,
            int requiredLevel = 0, ClassType[] allowedClasses = null, RaceType[] allowedRaces = null,
            ConsumableEffect consumeEffect = default)
        {
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.itemId = id;
            item.itemName = name;
            item.itemType = type;
            item.rarity = rarity;
            item.description = description;
            item.weight = weight;
            item.maxStackSize = maxStack;
            item.equipSlot = slot;
            item.statBonuses = stats;
            item.requiredLevel = requiredLevel;
            item.allowedClasses = allowedClasses ?? new ClassType[0];
            item.allowedRaces = allowedRaces ?? new RaceType[0];
            item.consumeEffect = consumeEffect;
            return item;
        }

        private static void EnsureDirectories()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects/Definitions/Items"))
            {
                if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects/Definitions"))
                    AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "Definitions");
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects/Definitions", "Items");
            }
            if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects/Definitions/LootTables"))
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects/Definitions", "LootTables");
        }
    }
}
#endif
