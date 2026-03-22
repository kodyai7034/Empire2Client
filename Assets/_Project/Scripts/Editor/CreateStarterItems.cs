#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;

/// <summary>
/// Generates all 43 starter ItemDefinitions, 18 LootTables, populates ItemDatabase,
/// and wires loot tables to MobDefinitions. Run via Empire2 > Create Starter Items and Loot.
/// Idempotent — safe to re-run.
/// </summary>
public static class CreateStarterItems
{
    private const string ItemDir = "Assets/_Project/ScriptableObjects/Definitions/Items";
    private const string LootDir = "Assets/_Project/ScriptableObjects/Definitions/LootTables";
    private const string ConfigDir = "Assets/_Project/ScriptableObjects/Definitions/Config";
    private const string MobDir = "Assets/_Project/ScriptableObjects/Definitions/Mobs";

    // ── Item Data ─────────────────────────────────────────────────

    private struct ItemData
    {
        public int id;
        public string name, description;
        public ItemType type;
        public ItemRarity rarity;
        public EquipSlot slot;
        public int reqLevel;
        public int str, sta, agi, dex, intel, wis;
        public int buyPrice, sellPrice, maxStack;
        public int dmgBonus;
        public float atkSpeed;
        public bool isRanged;
        public ConsumableEffectType effectType;
        public int effectAmount;
    }

    private static readonly ItemData[] Items = new ItemData[]
    {
        // ── Weapons (0-7) ──
        new ItemData { id=0,  name="Rusty Sword",    description="A dull blade, barely functional.",    type=ItemType.Weapon, rarity=ItemRarity.Common,   slot=EquipSlot.Primary,   reqLevel=1, str=3,              dmgBonus=2, atkSpeed=2.5f, buyPrice=10 },
        new ItemData { id=1,  name="Gnarled Staff",   description="A twisted branch used as a staff.",  type=ItemType.Weapon, rarity=ItemRarity.Common,   slot=EquipSlot.Primary,   reqLevel=1, intel=3,            dmgBonus=2, atkSpeed=3.0f, buyPrice=10 },
        new ItemData { id=2,  name="Chipped Dagger",  description="A small blade with a chipped edge.", type=ItemType.Weapon, rarity=ItemRarity.Common,   slot=EquipSlot.Primary,   reqLevel=1, dex=3,              dmgBonus=1, atkSpeed=1.8f, buyPrice=8 },
        new ItemData { id=3,  name="Cracked Bow",     description="A bow with hairline fractures.",     type=ItemType.Weapon, rarity=ItemRarity.Common,   slot=EquipSlot.Range,     reqLevel=1, agi=3,              dmgBonus=2, atkSpeed=3.0f, buyPrice=12, isRanged=true },
        new ItemData { id=4,  name="Bent Mace",       description="A mace with a crooked head.",        type=ItemType.Weapon, rarity=ItemRarity.Common,   slot=EquipSlot.Primary,   reqLevel=1, wis=3,              dmgBonus=2, atkSpeed=2.8f, buyPrice=10 },
        new ItemData { id=5,  name="Bronze Spear",    description="A sturdy spear tipped with bronze.", type=ItemType.Weapon, rarity=ItemRarity.Uncommon,  slot=EquipSlot.Primary,   reqLevel=5, str=8, sta=3,       dmgBonus=5, atkSpeed=2.5f, buyPrice=50 },
        new ItemData { id=6,  name="Worn Axe",        description="A well-used axe, still sharp.",      type=ItemType.Weapon, rarity=ItemRarity.Uncommon,  slot=EquipSlot.Primary,   reqLevel=5, str=6, agi=5,       dmgBonus=4, atkSpeed=2.2f, buyPrice=45 },
        new ItemData { id=7,  name="Wooden Shield",   description="A simple wooden shield.",            type=ItemType.Shield, rarity=ItemRarity.Common,   slot=EquipSlot.Secondary, reqLevel=3, sta=5,              buyPrice=20 },

        // ── Cloth Armor (8-12) — L1, +2 INT +1 WIS ──
        new ItemData { id=8,  name="Tattered Cloth Cap",     description="A threadbare cloth cap.",          type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Head,  reqLevel=1, intel=2, wis=1, buyPrice=5 },
        new ItemData { id=9,  name="Tattered Cloth Robe",    description="A worn cloth robe.",               type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Chest, reqLevel=1, intel=2, wis=1, buyPrice=8 },
        new ItemData { id=10, name="Tattered Cloth Pants",   description="Fraying cloth trousers.",          type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Legs,  reqLevel=1, intel=2, wis=1, buyPrice=6 },
        new ItemData { id=11, name="Tattered Cloth Gloves",  description="Thin cloth gloves.",               type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Hands, reqLevel=1, intel=2, wis=1, buyPrice=4 },
        new ItemData { id=12, name="Tattered Cloth Sandals", description="Worn cloth sandals.",              type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Feet,  reqLevel=1, intel=2, wis=1, buyPrice=4 },

        // ── Leather Armor (13-17) — L3, +3 AGI +2 DEX ──
        new ItemData { id=13, name="Cracked Leather Cap",      description="A hardened leather cap.",         type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Head,  reqLevel=3, agi=3, dex=2, buyPrice=12 },
        new ItemData { id=14, name="Cracked Leather Tunic",    description="A stiff leather tunic.",          type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Chest, reqLevel=3, agi=3, dex=2, buyPrice=18 },
        new ItemData { id=15, name="Cracked Leather Leggings", description="Worn leather leggings.",          type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Legs,  reqLevel=3, agi=3, dex=2, buyPrice=15 },
        new ItemData { id=16, name="Cracked Leather Gloves",   description="Rough leather gloves.",           type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Hands, reqLevel=3, agi=3, dex=2, buyPrice=10 },
        new ItemData { id=17, name="Cracked Leather Boots",    description="Scuffed leather boots.",          type=ItemType.Armor, rarity=ItemRarity.Common, slot=EquipSlot.Feet,  reqLevel=3, agi=3, dex=2, buyPrice=10 },

        // ── Chain Armor (18-22) — L5, +5 STR +3 STA ──
        new ItemData { id=18, name="Battered Chain Helm",       description="A dented chain mail helm.",       type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Head,  reqLevel=5, str=5, sta=3, buyPrice=30 },
        new ItemData { id=19, name="Battered Chain Haubergeon", description="A worn chain mail haubergeon.",   type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Chest, reqLevel=5, str=5, sta=3, buyPrice=45 },
        new ItemData { id=20, name="Battered Chain Greaves",    description="Scratched chain mail greaves.",   type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Legs,  reqLevel=5, str=5, sta=3, buyPrice=35 },
        new ItemData { id=21, name="Battered Chain Gauntlets",  description="Heavy chain mail gauntlets.",     type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Hands, reqLevel=5, str=5, sta=3, buyPrice=25 },
        new ItemData { id=22, name="Battered Chain Boots",      description="Sturdy chain mail boots.",        type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Feet,  reqLevel=5, str=5, sta=3, buyPrice=25 },

        // ── Plate Armor (23-27) — L8, +8 STR +5 STA ──
        new ItemData { id=23, name="Dented Plate Helm",        description="A heavy plate helm with dents.",   type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Head,  reqLevel=8, str=8, sta=5, buyPrice=60 },
        new ItemData { id=24, name="Dented Plate Breastplate", description="A thick plate breastplate.",       type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Chest, reqLevel=8, str=8, sta=5, buyPrice=90 },
        new ItemData { id=25, name="Dented Plate Legplates",   description="Heavy plate legplates.",           type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Legs,  reqLevel=8, str=8, sta=5, buyPrice=75 },
        new ItemData { id=26, name="Dented Plate Gauntlets",   description="Massive plate gauntlets.",         type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Hands, reqLevel=8, str=8, sta=5, buyPrice=50 },
        new ItemData { id=27, name="Dented Plate Sabatons",    description="Iron-plated sabatons.",            type=ItemType.Armor, rarity=ItemRarity.Uncommon, slot=EquipSlot.Feet,  reqLevel=8, str=8, sta=5, buyPrice=50 },

        // ── Consumables (28-32) ──
        new ItemData { id=28, name="Minor HP Potion",    description="Restores a small amount of health.",     type=ItemType.Consumable, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, buyPrice=5,  effectType=ConsumableEffectType.HealHP,            effectAmount=50 },
        new ItemData { id=29, name="Minor Mana Potion",  description="Restores a small amount of mana.",       type=ItemType.Consumable, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, buyPrice=5,  effectType=ConsumableEffectType.RestoreMana,        effectAmount=40 },
        new ItemData { id=30, name="Bandage",            description="A simple cloth bandage.",                 type=ItemType.Consumable, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, buyPrice=2,  effectType=ConsumableEffectType.HealHP,            effectAmount=25 },
        new ItemData { id=31, name="Ration",             description="A bundle of dried food.",                 type=ItemType.Consumable, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, buyPrice=1,  effectType=ConsumableEffectType.RestoreEndurance,  effectAmount=30 },
        new ItemData { id=32, name="Antidote",           description="A bitter herbal remedy.",                 type=ItemType.Consumable, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, buyPrice=3,  effectType=ConsumableEffectType.HealHP,            effectAmount=10 },

        // ── Vendor Trash (33-42) ──
        new ItemData { id=33, name="Rat Tail",       description="A severed rat tail. Vendors buy these.",       type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=1 },
        new ItemData { id=34, name="Spider Silk",    description="Sticky silk from a giant spider.",              type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=1 },
        new ItemData { id=35, name="Snake Fang",     description="A hollow fang from a giant snake.",             type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=1 },
        new ItemData { id=36, name="Bone Chips",     description="Fragments of old bone.",                        type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=2 },
        new ItemData { id=37, name="Wolf Pelt",      description="A rough wolf hide.",                            type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=3 },
        new ItemData { id=38, name="Orc Tooth",      description="A yellowed orc tooth.",                         type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=2 },
        new ItemData { id=39, name="Gnoll Ear",      description="A severed gnoll ear.",                          type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=3 },
        new ItemData { id=40, name="Zombie Flesh",   description="Putrid flesh from a zombie.",                   type=ItemType.Misc, rarity=ItemRarity.Common, slot=EquipSlot.None, maxStack=20, sellPrice=2 },
        new ItemData { id=41, name="Shadow Essence", description="A wisp of dark energy, faintly glowing.",       type=ItemType.Misc, rarity=ItemRarity.Uncommon, slot=EquipSlot.None, maxStack=20, sellPrice=5 },
        new ItemData { id=42, name="Dragon Scale",   description="A shimmering scale from a dragonide.",          type=ItemType.Misc, rarity=ItemRarity.Rare, slot=EquipSlot.None, maxStack=20, sellPrice=10 },
    };

    // ── Loot Table Data ───────────────────────────────────────────

    private struct LootData
    {
        public string mobAssetName;
        public LootTableEntry[] entries;
    }

    private static LootTableEntry E(int itemId, float chance, int min = 1, int max = 1)
        => new LootTableEntry { itemId = itemId, dropChance = chance, minCount = min, maxCount = max };

    private static readonly LootData[] LootTables = new LootData[]
    {
        new LootData { mobAssetName = "GiantRat",         entries = new[] { E(33, 0.70f), E(28, 0.10f) } },
        new LootData { mobAssetName = "GiantSnake",       entries = new[] { E(35, 0.70f), E(28, 0.10f) } },
        new LootData { mobAssetName = "GiantSpider",      entries = new[] { E(34, 0.70f, 1, 2), E(28, 0.15f), E(2, 0.03f) } },
        new LootData { mobAssetName = "WillOWisp",        entries = new[] { E(41, 0.60f), E(29, 0.15f), E(1, 0.03f) } },
        new LootData { mobAssetName = "DecayedSkeleton",  entries = new[] { E(36, 0.70f, 1, 2), E(28, 0.15f), E(0, 0.05f), E(7, 0.03f) } },
        new LootData { mobAssetName = "OrcPawn",          entries = new[] { E(38, 0.65f), E(30, 0.15f), E(0, 0.08f), E(13, 0.05f) } },
        new LootData { mobAssetName = "Wolf",             entries = new[] { E(37, 0.75f), E(30, 0.10f), E(2, 0.05f) } },
        new LootData { mobAssetName = "GnollPup",         entries = new[] { E(39, 0.65f), E(28, 0.15f), E(14, 0.08f), E(4, 0.05f) } },
        new LootData { mobAssetName = "GnollScout",       entries = new[] { E(39, 0.60f, 1, 2), E(28, 0.15f), E(15, 0.12f), E(6, 0.08f), E(18, 0.05f) } },
        new LootData { mobAssetName = "OrcWarrior",       entries = new[] { E(38, 0.60f, 1, 2), E(29, 0.12f), E(16, 0.12f), E(5, 0.08f), E(19, 0.05f) } },
        new LootData { mobAssetName = "Zombie",           entries = new[] { E(40, 0.70f), E(28, 0.15f), E(17, 0.10f), E(20, 0.08f) } },
        new LootData { mobAssetName = "SkeletonArcher",   entries = new[] { E(36, 0.65f, 1, 2), E(29, 0.12f), E(3, 0.10f), E(21, 0.08f) } },
        new LootData { mobAssetName = "WildBoar",         entries = new[] { E(37, 0.60f), E(30, 0.15f), E(22, 0.12f), E(23, 0.08f) } },
        new LootData { mobAssetName = "OrcCenturion",     entries = new[] { E(38, 0.55f, 1, 2), E(28, 0.15f), E(24, 0.15f), E(5, 0.12f), E(25, 0.08f) } },
        new LootData { mobAssetName = "GnollFangmaster",  entries = new[] { E(39, 0.55f, 1, 2), E(29, 0.15f), E(26, 0.15f), E(6, 0.12f), E(27, 0.08f) } },
        new LootData { mobAssetName = "SkeletonCaptain",  entries = new[] { E(36, 0.50f, 1, 3), E(28, 0.20f, 1, 2), E(23, 0.20f), E(0, 0.15f), E(7, 0.10f) } },
        new LootData { mobAssetName = "ShadowWolf",       entries = new[] { E(41, 0.70f, 1, 2), E(37, 0.50f), E(24, 0.20f), E(6, 0.15f) } },
        new LootData { mobAssetName = "DragonideBoss",    entries = new[] { E(42, 1.00f, 1, 3), E(5, 0.50f), E(6, 0.50f), E(25, 0.40f), E(26, 0.40f), E(27, 0.40f), E(28, 0.80f, 1, 3), E(29, 0.80f, 1, 3) } },
    };

    // ── Menu Command ──────────────────────────────────────────────

    [MenuItem("Empire2/Create Starter Items and Loot")]
    public static void Create()
    {
        EnsureDirectories();

        // Generate items
        var itemAssets = new ItemDefinition[Items.Length];
        for (int i = 0; i < Items.Length; i++)
            itemAssets[i] = CreateItemDefinition(Items[i]);

        // Create/update ItemDatabase
        CreateOrUpdateItemDatabase(itemAssets);

        // Generate loot tables
        int lootCount = 0;
        for (int i = 0; i < LootTables.Length; i++)
        {
            CreateLootTable(LootTables[i]);
            lootCount++;
        }

        // Wire loot tables to mob definitions
        int wireCount = WireLootTablesToMobs();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[CreateStarterItems] Created {itemAssets.Length} items, {lootCount} loot tables, wired {wireCount} mobs. ItemDatabase has {itemAssets.Length} entries.");
    }

    // ── Item Generation ───────────────────────────────────────────

    private static ItemDefinition CreateItemDefinition(ItemData data)
    {
        string assetName = data.name.Replace(" ", "").Replace("'", "").Replace("-", "");
        string path = $"{ItemDir}/{assetName}.asset";

        var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
        if (item == null)
        {
            item = ScriptableObject.CreateInstance<ItemDefinition>();
            AssetDatabase.CreateAsset(item, path);
        }

        item.itemId = data.id;
        item.itemName = data.name;
        item.description = data.description;
        item.icon = null;
        item.itemType = data.type;
        item.rarity = data.rarity;
        item.weight = 0.1f;
        item.maxStackSize = data.maxStack > 0 ? data.maxStack : 1;
        item.equipSlot = data.slot;
        item.requiredLevel = data.reqLevel;
        item.allowedRaces = null;
        item.allowedClasses = null;
        item.buyPrice = data.buyPrice;
        item.sellPrice = data.sellPrice;

        // Stat bonuses
        item.statBonuses = new CharacterStats();
        if (data.str > 0) item.statBonuses.SetStat(StatType.Strength, data.str);
        if (data.sta > 0) item.statBonuses.SetStat(StatType.Stamina, data.sta);
        if (data.agi > 0) item.statBonuses.SetStat(StatType.Agility, data.agi);
        if (data.dex > 0) item.statBonuses.SetStat(StatType.Dexterity, data.dex);
        if (data.intel > 0) item.statBonuses.SetStat(StatType.Intelligence, data.intel);
        if (data.wis > 0) item.statBonuses.SetStat(StatType.Wisdom, data.wis);

        // Weapon fields
        item.isRanged = data.isRanged;
        item.weaponRange = data.isRanged ? 30f : 3f;
        item.weaponAttackSpeed = data.atkSpeed;
        item.weaponDamageBonus = data.dmgBonus;

        // Consumable fields
        item.consumeEffect = new ConsumableEffect
        {
            effectType = data.effectType,
            amount = data.effectAmount
        };

        EditorUtility.SetDirty(item);
        return item;
    }

    // ── ItemDatabase ──────────────────────────────────────────────

    private static void CreateOrUpdateItemDatabase(ItemDefinition[] items)
    {
        string path = $"{ConfigDir}/ItemDatabase.asset";
        var db = AssetDatabase.LoadAssetAtPath<ItemDatabase>(path);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<ItemDatabase>();
            AssetDatabase.CreateAsset(db, path);
        }

        db.items = items;
        EditorUtility.SetDirty(db);
    }

    // ── Loot Table Generation ─────────────────────────────────────

    private static void CreateLootTable(LootData data)
    {
        string path = $"{LootDir}/LootTable_{data.mobAssetName}.asset";
        var table = AssetDatabase.LoadAssetAtPath<LootTable>(path);
        if (table == null)
        {
            table = ScriptableObject.CreateInstance<LootTable>();
            AssetDatabase.CreateAsset(table, path);
        }

        table.entries = data.entries;
        EditorUtility.SetDirty(table);
    }

    // ── Wire Loot Tables to MobDefinitions ────────────────────────

    private static int WireLootTablesToMobs()
    {
        int wired = 0;
        foreach (var lootData in LootTables)
        {
            string mobPath = $"{MobDir}/{lootData.mobAssetName}.asset";
            var mob = AssetDatabase.LoadAssetAtPath<MobDefinition>(mobPath);
            if (mob == null)
            {
                Debug.LogWarning($"[CreateStarterItems] MobDefinition not found: {mobPath}");
                continue;
            }

            string lootPath = $"{LootDir}/LootTable_{lootData.mobAssetName}.asset";
            var lootTable = AssetDatabase.LoadAssetAtPath<LootTable>(lootPath);
            if (lootTable == null) continue;

            mob.lootTable = lootTable;
            EditorUtility.SetDirty(mob);
            wired++;
        }
        return wired;
    }

    // ── Helpers ────────────────────────────────────────────────────

    private static void EnsureDirectories()
    {
        EnsureDir("Assets/_Project/ScriptableObjects/Definitions", "Items");
        EnsureDir("Assets/_Project/ScriptableObjects/Definitions", "LootTables");
        EnsureDir("Assets/_Project/ScriptableObjects/Definitions", "Config");
    }

    private static void EnsureDir(string parent, string folder)
    {
        string full = $"{parent}/{folder}";
        if (!AssetDatabase.IsValidFolder(full))
            AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
