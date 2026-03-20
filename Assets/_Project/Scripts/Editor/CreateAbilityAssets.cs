using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;

/// <summary>
/// Creates AbilityDefinition ScriptableObject assets for all 16 classes.
/// Also wires the startingAbilities arrays on ClassDefinition assets.
/// Run via Empire2 > Create Ability Assets.
/// </summary>
public static class CreateAbilityAssets
{
    private const string AbilityPath = "Assets/_Project/ScriptableObjects/Definitions/Abilities/";
    private const string ClassPath = "Assets/_Project/ScriptableObjects/Definitions/Classes/";

    [MenuItem("Empire2/Create Ability Assets")]
    public static void Create()
    {
        // Ensure folder exists
        if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects/Definitions/Abilities"))
        {
            AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects/Definitions", "Abilities");
        }

        // ── Wizard Abilities (6) ──────────────────────────────────
        var magicMissile = CreateAbility("MagicMissile", new AbilityData
        {
            abilityName = "Magic Missile",
            description = "A bolt of pure arcane energy.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 20,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 1.5f,
            cooldownDuration = 6f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f
        });

        var fireball = CreateAbility("Fireball", new AbilityData
        {
            abilityName = "Fireball",
            description = "A ball of searing flame.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 50,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 3f,
            cooldownDuration = 12f,
            range = 40f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1.2f
        });

        var iceComet = CreateAbility("IceComet", new AbilityData
        {
            abilityName = "Ice Comet",
            description = "A devastating shard of ice from the heavens.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 75,
            damageType = ResistType.Cold,
            costType = ResourceCostType.Mana,
            manaCost = 40,
            castTime = 4f,
            cooldownDuration = 18f,
            range = 40f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1.5f
        });

        var shieldOfFire = CreateAbility("ShieldOfFire", new AbilityData
        {
            abilityName = "Shield of Fire",
            description = "Surrounds caster with a shield of flame that burns melee attackers.",
            effectType = EffectType.DamageShield,
            targetType = AbilityTargetType.Self,
            baseAmount = 10,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 30f,
            range = 0f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0.5f,
            effectDuration = 60f
        });

        var cinderburst = CreateAbility("Cinderburst", new AbilityData
        {
            abilityName = "Cinderburst",
            description = "A quick burst of cinders that scorches the target.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 30,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 1.5f,
            cooldownDuration = 6f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0.9f
        });

        var rimeOfAnguish = CreateAbility("RimeOfAnguish", new AbilityData
        {
            abilityName = "Rime of Anguish",
            description = "Encases the target in creeping frost that deals sustained cold damage.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 12,
            damageType = ResistType.Cold,
            costType = ResourceCostType.Mana,
            manaCost = 35,
            castTime = 3f,
            cooldownDuration = 18f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        WireClassAbilities("Wizard", new[] { magicMissile, fireball, iceComet, shieldOfFire, cinderburst, rimeOfAnguish });

        // ── Warrior Abilities (5) ─────────────────────────────────
        var kick = CreateAbility("Kick", new AbilityData
        {
            abilityName = "Kick",
            description = "A swift kick that interrupts and damages.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 15,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 10,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 0.8f
        });

        var bash = CreateAbility("Bash", new AbilityData
        {
            abilityName = "Bash",
            description = "A powerful shield bash.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 20,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 15,
            castTime = 0f,
            cooldownDuration = 10f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1f
        });

        var taunt = CreateAbility("Taunt", new AbilityData
        {
            abilityName = "Taunt",
            description = "Forces the target to attack you.",
            effectType = EffectType.Taunt,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.None,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 15f,
            scalingStat = StatType.Charisma,
            scalingRatio = 0f
        });

        var ironbarkStance = CreateAbility("IronbarkStance", new AbilityData
        {
            abilityName = "Ironbark Stance",
            description = "Assumes a defensive posture, hardening resolve against incoming blows.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Self,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 20,
            castTime = 0f,
            cooldownDuration = 60f,
            range = 0f,
            scalingStat = StatType.Stamina,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Stamina, flatBonus = 15 }
        });

        var sunderingStrike = CreateAbility("SunderingStrike", new AbilityData
        {
            abilityName = "Sundering Strike",
            description = "A devastating overhead blow that cleaves through armor.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 35,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 25,
            castTime = 0f,
            cooldownDuration = 12f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1.2f
        });

        WireClassAbilities("Warrior", new[] { kick, bash, taunt, ironbarkStance, sunderingStrike });

        // ── Cleric Abilities (6) ──────────────────────────────────
        var minorHeal = CreateAbility("MinorHeal", new AbilityData
        {
            abilityName = "Minor Heal",
            description = "A quick healing prayer.",
            effectType = EffectType.Heal,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 40,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 2f,
            cooldownDuration = 4f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        var heal = CreateAbility("Heal", new AbilityData
        {
            abilityName = "Heal",
            description = "A powerful healing invocation.",
            effectType = EffectType.Heal,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 100,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 3.5f,
            cooldownDuration = 8f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1.2f
        });

        var holyStrike = CreateAbility("HolyStrike", new AbilityData
        {
            abilityName = "Holy Strike",
            description = "Smites the target with divine power.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 35,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2.5f,
            cooldownDuration = 10f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        var celestialRemedy = CreateAbility("CelestialRemedy", new AbilityData
        {
            abilityName = "Celestial Remedy",
            description = "Channels divine light that mends wounds over time.",
            effectType = EffectType.HoT,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 15,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 2.5f,
            cooldownDuration = 10f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 24f,
            tickInterval = 6f
        });

        var ardentGuard = CreateAbility("ArdentGuard", new AbilityData
        {
            abilityName = "Ardent Guard",
            description = "Surrounds an ally with divine thorns that punish attackers.",
            effectType = EffectType.DamageShield,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 8,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 3f,
            cooldownDuration = 45f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 0.5f,
            effectDuration = 60f
        });

        var yaulpOfResolve = CreateAbility("YaulpOfResolve", new AbilityData
        {
            abilityName = "Yaulp of Resolve",
            description = "A fierce battle hymn that bolsters the caster's combat prowess.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Self,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 0f,
            cooldownDuration = 90f,
            range = 0f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 10 }
        });

        WireClassAbilities("Cleric", new[] { minorHeal, heal, holyStrike, celestialRemedy, ardentGuard, yaulpOfResolve });

        // ── Paladin Abilities (5) ─────────────────────────────────
        var brilliantConviction = CreateAbility("BrilliantConviction", new AbilityData
        {
            abilityName = "Brilliant Conviction",
            description = "Strikes with holy purpose, searing the target with righteous force.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 25,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 15,
            castTime = 0f,
            cooldownDuration = 8f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1f
        });

        var resoluteStand = CreateAbility("ResoluteStand", new AbilityData
        {
            abilityName = "Resolute Stand",
            description = "Commands the target's attention with unwavering authority.",
            effectType = EffectType.Taunt,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.None,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 15f,
            scalingStat = StatType.Charisma,
            scalingRatio = 0f
        });

        var hallowedTouch = CreateAbility("HallowedTouch", new AbilityData
        {
            abilityName = "Hallowed Touch",
            description = "Channels divine warmth to mend an ally's wounds.",
            effectType = EffectType.Heal,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 60,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 10f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        var consecratedThorn = CreateAbility("ConsecratedThorn", new AbilityData
        {
            abilityName = "Consecrated Thorn",
            description = "Wraps the caster in blessed thorns that punish melee attackers.",
            effectType = EffectType.DamageShield,
            targetType = AbilityTargetType.Self,
            baseAmount = 6,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2.5f,
            cooldownDuration = 45f,
            range = 0f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 0.5f,
            effectDuration = 60f
        });

        var lightOfRetribution = CreateAbility("LightOfRetribution", new AbilityData
        {
            abilityName = "Light of Retribution",
            description = "Calls down a column of divine fire upon the wicked.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 30,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2.5f,
            cooldownDuration = 12f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        WireClassAbilities("Paladin", new[] { brilliantConviction, resoluteStand, hallowedTouch, consecratedThorn, lightOfRetribution });

        // ── Shadow Knight Abilities (6) ───────────────────────────
        var abyssalCleave = CreateAbility("AbyssalCleave", new AbilityData
        {
            abilityName = "Abyssal Cleave",
            description = "A dark-infused melee strike that spreads corruption.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 25,
            damageType = ResistType.Disease,
            costType = ResourceCostType.Endurance,
            enduranceCost = 15,
            castTime = 0f,
            cooldownDuration = 8f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1f
        });

        var dreadfulPresence = CreateAbility("DreadfulPresence", new AbilityData
        {
            abilityName = "Dreadful Presence",
            description = "Emanates an aura of terror that forces the target to face you.",
            effectType = EffectType.Taunt,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.None,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 15f,
            scalingStat = StatType.Charisma,
            scalingRatio = 0f
        });

        var siphonVitae = CreateAbility("SiphonVitae", new AbilityData
        {
            abilityName = "Siphon Vitae",
            description = "Draws the lifeforce from the target in a burst of dark energy.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 35,
            damageType = ResistType.Disease,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 2.5f,
            cooldownDuration = 12f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f
        });

        var festeringCaress = CreateAbility("FesteringCaress", new AbilityData
        {
            abilityName = "Festering Caress",
            description = "Infects the target with a virulent plague that worsens over time.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 10,
            damageType = ResistType.Poison,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 2f,
            cooldownDuration = 15f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        var cloakOfTheCondemned = CreateAbility("CloakOfTheCondemned", new AbilityData
        {
            abilityName = "Cloak of the Condemned",
            description = "Wraps the caster in necrotic energy that harms melee attackers.",
            effectType = EffectType.DamageShield,
            targetType = AbilityTargetType.Self,
            baseAmount = 7,
            damageType = ResistType.Disease,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2.5f,
            cooldownDuration = 45f,
            range = 0f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0.5f,
            effectDuration = 60f
        });

        var spurnTheLiving = CreateAbility("SpurnTheLiving", new AbilityData
        {
            abilityName = "Spurn the Living",
            description = "Curses the target, weakening their resolve and combat effectiveness.",
            effectType = EffectType.Debuff,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 1.5f,
            cooldownDuration = 30f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0f,
            effectDuration = 36f,
            statModifier = new StatModifier { stat = StatType.Strength, flatBonus = -10 }
        });

        WireClassAbilities("ShadowKnight", new[] { abyssalCleave, dreadfulPresence, siphonVitae, festeringCaress, cloakOfTheCondemned, spurnTheLiving });

        // ── Ranger Abilities (5) ──────────────────────────────────
        var thornstrike = CreateAbility("Thornstrike", new AbilityData
        {
            abilityName = "Thornstrike",
            description = "A rapid melee thrust guided by primal instinct.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 20,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 12,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 3f,
            scalingStat = StatType.Dexterity,
            scalingRatio = 1f
        });

        var heartseekerArrow = CreateAbility("HeartseekerArrow", new AbilityData
        {
            abilityName = "Heartseeker Arrow",
            description = "A perfectly aimed shot that finds the gap in any defense.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 40,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 20,
            castTime = 0f,
            cooldownDuration = 12f,
            range = 40f,
            scalingStat = StatType.Dexterity,
            scalingRatio = 1f
        });

        var falconsFlame = CreateAbility("FalconsFlame", new AbilityData
        {
            abilityName = "Falcon's Flame",
            description = "Conjures a bolt of nature's fire to scorch the target.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 30,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 2f,
            cooldownDuration = 10f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        var briarEmbrace = CreateAbility("BriarEmbrace", new AbilityData
        {
            abilityName = "Briar Embrace",
            description = "Envelops the target in toxic thorns that poison over time.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 8,
            damageType = ResistType.Poison,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 1.5f,
            cooldownDuration = 15f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        var sylvanMending = CreateAbility("SylvanMending", new AbilityData
        {
            abilityName = "Sylvan Mending",
            description = "Draws upon the forest's vitality to heal one's own wounds.",
            effectType = EffectType.Heal,
            targetType = AbilityTargetType.Self,
            baseAmount = 50,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 3f,
            cooldownDuration = 15f,
            range = 0f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        WireClassAbilities("Ranger", new[] { thornstrike, heartseekerArrow, falconsFlame, briarEmbrace, sylvanMending });

        // ── Druid Abilities (6) ───────────────────────────────────
        var driftingEmber = CreateAbility("DriftingEmber", new AbilityData
        {
            abilityName = "Drifting Ember",
            description = "Sends a wisp of living flame to singe the target.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 25,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 1.5f,
            cooldownDuration = 6f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        var creepingFrostveil = CreateAbility("CreepingFrostveil", new AbilityData
        {
            abilityName = "Creeping Frostveil",
            description = "Blankets the target in an unnatural frost that seeps into their bones.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 10,
            damageType = ResistType.Cold,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 2.5f,
            cooldownDuration = 15f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        var verdantSurge = CreateAbility("VerdantSurge", new AbilityData
        {
            abilityName = "Verdant Surge",
            description = "Calls upon the vitality of the earth to mend grievous wounds.",
            effectType = EffectType.Heal,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 65,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 8f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        var renewalOfTheGrove = CreateAbility("RenewalOfTheGrove", new AbilityData
        {
            abilityName = "Renewal of the Grove",
            description = "Weaves regenerative nature magic that heals over time.",
            effectType = EffectType.HoT,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 12,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 10f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 24f,
            tickInterval = 6f
        });

        var skinOfTheBriar = CreateAbility("SkinOfTheBriar", new AbilityData
        {
            abilityName = "Skin of the Briar",
            description = "Coats an ally in thorny bark that retaliates against attackers.",
            effectType = EffectType.DamageShield,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 7,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 45f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 0.5f,
            effectDuration = 60f
        });

        var tempestOfAsh = CreateAbility("TempestOfAsh", new AbilityData
        {
            abilityName = "Tempest of Ash",
            description = "Unleashes a devastating storm of volcanic fire and cinder.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 55,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 35,
            castTime = 3.5f,
            cooldownDuration = 15f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1.2f
        });

        WireClassAbilities("Druid", new[] { driftingEmber, creepingFrostveil, verdantSurge, renewalOfTheGrove, skinOfTheBriar, tempestOfAsh });

        // ── Shaman Abilities (6) ──────────────────────────────────
        var venomOfTheFang = CreateAbility("VenomOfTheFang", new AbilityData
        {
            abilityName = "Venom of the Fang",
            description = "Injects spiritual venom that corrodes the target from within.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 12,
            damageType = ResistType.Poison,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 1.5f,
            cooldownDuration = 12f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        var malaiseOfWithering = CreateAbility("MalaiseOfWithering", new AbilityData
        {
            abilityName = "Malaise of Withering",
            description = "Afflicts the target with a wasting disease that drains their vitality.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 10,
            damageType = ResistType.Disease,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 2f,
            cooldownDuration = 15f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 36f,
            tickInterval = 6f
        });

        var spiritSuccor = CreateAbility("SpiritSuccor", new AbilityData
        {
            abilityName = "Spirit Succor",
            description = "Calls upon ancestral spirits to mend an ally's wounds.",
            effectType = EffectType.Heal,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 60,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 8f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        var torpidBalm = CreateAbility("TorpidBalm", new AbilityData
        {
            abilityName = "Torpid Balm",
            description = "Applies a potent spiritual salve that regenerates health over time.",
            effectType = EffectType.HoT,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 18,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 3f,
            cooldownDuration = 12f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        var turgursLament = CreateAbility("TurgursLament", new AbilityData
        {
            abilityName = "Turgur's Lament",
            description = "A powerful curse that saps the target's speed and coordination.",
            effectType = EffectType.Debuff,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 3f,
            cooldownDuration = 45f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 0f,
            effectDuration = 60f,
            statModifier = new StatModifier { stat = StatType.Agility, flatBonus = -15 }
        });

        var spectralFist = CreateAbility("SpectralFist", new AbilityData
        {
            abilityName = "Spectral Fist",
            description = "Hurls a fist of spiritual energy at the target.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 30,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 8f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f
        });

        WireClassAbilities("Shaman", new[] { venomOfTheFang, malaiseOfWithering, spiritSuccor, torpidBalm, turgursLament, spectralFist });

        // ── Monk Abilities (5) ────────────────────────────────────
        var crescentHeel = CreateAbility("CrescentHeel", new AbilityData
        {
            abilityName = "Crescent Heel",
            description = "A precise spinning heel kick that catches opponents off-guard.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 18,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 10,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 3f,
            scalingStat = StatType.Agility,
            scalingRatio = 1f
        });

        var tigersLashing = CreateAbility("TigersLashing", new AbilityData
        {
            abilityName = "Tiger's Lashing",
            description = "A ferocious combination of strikes mimicking the great cat.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 30,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 18,
            castTime = 0f,
            cooldownDuration = 10f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1f
        });

        var shatterPalm = CreateAbility("ShatterPalm", new AbilityData
        {
            abilityName = "Shatter Palm",
            description = "Focuses all inner energy into a single devastating palm strike.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 45,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 25,
            castTime = 0f,
            cooldownDuration = 15f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1.3f
        });

        var vigilOfTheTranquil = CreateAbility("VigilOfTheTranquil", new AbilityData
        {
            abilityName = "Vigil of the Tranquil",
            description = "Enters a meditative stance, centering the body and spirit.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Self,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 15,
            castTime = 0f,
            cooldownDuration = 60f,
            range = 0f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Agility, flatBonus = 10 }
        });

        var mendSinew = CreateAbility("MendSinew", new AbilityData
        {
            abilityName = "Mend Sinew",
            description = "Channels discipline to knit torn muscle and bone over time.",
            effectType = EffectType.HoT,
            targetType = AbilityTargetType.Self,
            baseAmount = 8,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 20,
            castTime = 0f,
            cooldownDuration = 30f,
            range = 0f,
            scalingStat = StatType.Stamina,
            scalingRatio = 1f,
            effectDuration = 24f,
            tickInterval = 6f
        });

        WireClassAbilities("Monk", new[] { crescentHeel, tigersLashing, shatterPalm, vigilOfTheTranquil, mendSinew });

        // ── Rogue Abilities (5) ───────────────────────────────────
        var laceration = CreateAbility("Laceration", new AbilityData
        {
            abilityName = "Laceration",
            description = "A quick, precise slash that opens a shallow wound.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 18,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 10,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 3f,
            scalingStat = StatType.Dexterity,
            scalingRatio = 1f
        });

        var hemorrhagicPierce = CreateAbility("HemorrhagicPierce", new AbilityData
        {
            abilityName = "Hemorrhagic Pierce",
            description = "A deep stab with a poisoned blade that causes persistent bleeding.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 8,
            damageType = ResistType.Poison,
            costType = ResourceCostType.Endurance,
            enduranceCost = 20,
            castTime = 0f,
            cooldownDuration = 15f,
            range = 3f,
            scalingStat = StatType.Dexterity,
            scalingRatio = 1f,
            effectDuration = 24f,
            tickInterval = 6f
        });

        var assassination = CreateAbility("Assassination", new AbilityData
        {
            abilityName = "Assassination",
            description = "A devastating strike aimed at vital organs for maximum lethality.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 60,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 30,
            castTime = 0f,
            cooldownDuration = 18f,
            range = 3f,
            scalingStat = StatType.Dexterity,
            scalingRatio = 1.5f
        });

        var envenomedBlade = CreateAbility("EnvenomedBlade", new AbilityData
        {
            abilityName = "Envenomed Blade",
            description = "Coats the weapon in a virulent toxin, enhancing strikes.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Self,
            baseAmount = 0,
            damageType = ResistType.Poison,
            costType = ResourceCostType.Endurance,
            enduranceCost = 15,
            castTime = 0f,
            cooldownDuration = 60f,
            range = 0f,
            scalingStat = StatType.Dexterity,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Dexterity, flatBonus = 10 }
        });

        var evade = CreateAbility("Evade", new AbilityData
        {
            abilityName = "Evade",
            description = "Heightens reflexes, increasing the chance to dodge incoming attacks.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Self,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 10,
            castTime = 0f,
            cooldownDuration = 45f,
            range = 0f,
            scalingStat = StatType.Agility,
            scalingRatio = 0f,
            effectDuration = 30f,
            statModifier = new StatModifier { stat = StatType.Agility, flatBonus = 15 }
        });

        WireClassAbilities("Rogue", new[] { laceration, hemorrhagicPierce, assassination, envenomedBlade, evade });

        // ── Berserker Abilities (5) ───────────────────────────────
        var recklessChop = CreateAbility("RecklessChop", new AbilityData
        {
            abilityName = "Reckless Chop",
            description = "A wild, frenzied swing that sacrifices precision for power.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 20,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 10,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1f
        });

        var frenzyOfTheAncients = CreateAbility("FrenzyOfTheAncients", new AbilityData
        {
            abilityName = "Frenzy of the Ancients",
            description = "Channels the fury of ancestral berserkers into a powerful blow.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 35,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 20,
            castTime = 0f,
            cooldownDuration = 10f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1.2f
        });

        var headlongFury = CreateAbility("HeadlongFury", new AbilityData
        {
            abilityName = "Headlong Fury",
            description = "An all-or-nothing berserker charge that devastates on impact.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 55,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 30,
            castTime = 0f,
            cooldownDuration = 15f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1.5f
        });

        var bloodFrenzy = CreateAbility("BloodFrenzy", new AbilityData
        {
            abilityName = "Blood Frenzy",
            description = "Enters a state of primal rage, fueling devastating attacks.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Self,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 20,
            castTime = 0f,
            cooldownDuration = 60f,
            range = 0f,
            scalingStat = StatType.Strength,
            scalingRatio = 0f,
            effectDuration = 60f,
            statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 20 }
        });

        var volleyOfAxes = CreateAbility("VolleyOfAxes", new AbilityData
        {
            abilityName = "Volley of Axes",
            description = "Hurls a barrage of throwing axes at the target from range.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 30,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 25,
            castTime = 0f,
            cooldownDuration = 12f,
            range = 20f,
            scalingStat = StatType.Strength,
            scalingRatio = 1f
        });

        WireClassAbilities("Berserker", new[] { recklessChop, frenzyOfTheAncients, headlongFury, bloodFrenzy, volleyOfAxes });

        // ── Bard Abilities (6) — All instant cast ─────────────────
        var chantOfFlame = CreateAbility("ChantOfFlame", new AbilityData
        {
            abilityName = "Chant of Flame",
            description = "A rhythmic incantation that sets the target ablaze with each verse.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 6,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 10,
            castTime = 0f,
            cooldownDuration = 8f,
            range = 30f,
            scalingStat = StatType.Charisma,
            scalingRatio = 1f,
            effectDuration = 18f,
            tickInterval = 6f
        });

        var psalmOfWarmth = CreateAbility("PsalmOfWarmth", new AbilityData
        {
            abilityName = "Psalm of Warmth",
            description = "A soothing melody that gradually mends wounds with each refrain.",
            effectType = EffectType.HoT,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 8,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 12,
            castTime = 0f,
            cooldownDuration = 10f,
            range = 30f,
            scalingStat = StatType.Charisma,
            scalingRatio = 1f,
            effectDuration = 18f,
            tickInterval = 6f
        });

        var verseOfCourage = CreateAbility("VerseOfCourage", new AbilityData
        {
            abilityName = "Verse of Courage",
            description = "An inspiring verse that bolsters an ally's combat prowess.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 10,
            castTime = 0f,
            cooldownDuration = 30f,
            range = 30f,
            scalingStat = StatType.Charisma,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 10 }
        });

        var kelinsLucidRefrain = CreateAbility("KelinsLucidRefrain", new AbilityData
        {
            abilityName = "Kelin's Lucid Refrain",
            description = "A crystalline melody that sharpens the mind and restores clarity.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 0f,
            cooldownDuration = 45f,
            range = 30f,
            scalingStat = StatType.Charisma,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Wisdom, flatBonus = 15 }
        });

        var dirgeOfTheHollow = CreateAbility("DirgeOfTheHollow", new AbilityData
        {
            abilityName = "Dirge of the Hollow",
            description = "A mournful dirge that saps the target's will and slows their actions.",
            effectType = EffectType.Debuff,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 0f,
            cooldownDuration = 30f,
            range = 30f,
            scalingStat = StatType.Charisma,
            scalingRatio = 0f,
            effectDuration = 36f,
            statModifier = new StatModifier { stat = StatType.Agility, flatBonus = -10 }
        });

        var bladeFlourish = CreateAbility("BladeFlourish", new AbilityData
        {
            abilityName = "Blade Flourish",
            description = "A dazzling display of swordplay that slashes the target.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 15,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 12,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 3f,
            scalingStat = StatType.Dexterity,
            scalingRatio = 1f
        });

        WireClassAbilities("Bard", new[] { chantOfFlame, psalmOfWarmth, verseOfCourage, kelinsLucidRefrain, dirgeOfTheHollow, bladeFlourish });

        // ── Necromancer Abilities (6) ─────────────────────────────
        var igniteMarrow = CreateAbility("IgniteMarrow", new AbilityData
        {
            abilityName = "Ignite Marrow",
            description = "Sets the target's bones ablaze from within with necrotic fire.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 30,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 8f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f
        });

        var cessationOfLife = CreateAbility("CessationOfLife", new AbilityData
        {
            abilityName = "Cessation of Life",
            description = "A creeping toxin that gradually extinguishes the target's vitality.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 12,
            damageType = ResistType.Poison,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 2.5f,
            cooldownDuration = 15f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        var boilBlood = CreateAbility("BoilBlood", new AbilityData
        {
            abilityName = "Boil Blood",
            description = "Superheats the target's blood, causing agonizing damage over time.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 14,
            damageType = ResistType.Disease,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 3f,
            cooldownDuration = 18f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f,
            effectDuration = 36f,
            tickInterval = 6f
        });

        var darkPact = CreateAbility("DarkPact", new AbilityData
        {
            abilityName = "Dark Pact",
            description = "Bargains with dark forces to mend the caster's flesh.",
            effectType = EffectType.Heal,
            targetType = AbilityTargetType.Self,
            baseAmount = 50,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 15f,
            range = 0f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f
        });

        var shroudOfUnlife = CreateAbility("ShroudOfUnlife", new AbilityData
        {
            abilityName = "Shroud of Unlife",
            description = "Wraps the caster in necrotic miasma that harms those who strike.",
            effectType = EffectType.DamageShield,
            targetType = AbilityTargetType.Self,
            baseAmount = 8,
            damageType = ResistType.Disease,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 45f,
            range = 0f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0.5f,
            effectDuration = 60f
        });

        var invokeDread = CreateAbility("InvokeDread", new AbilityData
        {
            abilityName = "Invoke Dread",
            description = "Projects overwhelming terror into the target's mind.",
            effectType = EffectType.Debuff,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 30f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0f,
            effectDuration = 36f,
            statModifier = new StatModifier { stat = StatType.Wisdom, flatBonus = -10 }
        });

        WireClassAbilities("Necromancer", new[] { igniteMarrow, cessationOfLife, boilBlood, darkPact, shroudOfUnlife, invokeDread });

        // ── Magician Abilities (5) ────────────────────────────────
        var burnout = CreateAbility("Burnout", new AbilityData
        {
            abilityName = "Burnout",
            description = "Channels raw elemental fire in a concentrated burst.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 35,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 8f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f
        });

        var shockOfFiresteel = CreateAbility("ShockOfFiresteel", new AbilityData
        {
            abilityName = "Shock of Firesteel",
            description = "Summons a lance of molten metal that explodes on impact.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 60,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 35,
            castTime = 3.5f,
            cooldownDuration = 15f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1.3f
        });

        var boltOfMoltenSlag = CreateAbility("BoltOfMoltenSlag", new AbilityData
        {
            abilityName = "Bolt of Molten Slag",
            description = "Hurls a searing bolt of liquefied rock and metal.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 40,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 2.5f,
            cooldownDuration = 10f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1.1f
        });

        var elementalCarapace = CreateAbility("ElementalCarapace", new AbilityData
        {
            abilityName = "Elemental Carapace",
            description = "Encases an ally in elemental armor that scorches attackers.",
            effectType = EffectType.DamageShield,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 10,
            damageType = ResistType.Fire,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 30f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0.5f,
            effectDuration = 60f
        });

        var summonedFroststone = CreateAbility("SummonedFroststone", new AbilityData
        {
            abilityName = "Summoned Froststone",
            description = "Conjures a jagged shard of elemental ice and hurls it at the target.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 45,
            damageType = ResistType.Cold,
            costType = ResourceCostType.Mana,
            manaCost = 30,
            castTime = 3f,
            cooldownDuration = 12f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1.2f
        });

        WireClassAbilities("Magician", new[] { burnout, shockOfFiresteel, boltOfMoltenSlag, elementalCarapace, summonedFroststone });

        // ── Enchanter Abilities (6) ───────────────────────────────
        var suffocatingWhisper = CreateAbility("SuffocatingWhisper", new AbilityData
        {
            abilityName = "Suffocating Whisper",
            description = "Projects a psychic assault that crushes the target's thoughts.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 20,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 1.5f,
            cooldownDuration = 6f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f
        });

        var languish = CreateAbility("Languish", new AbilityData
        {
            abilityName = "Languish",
            description = "Drains the target's willpower, dealing sustained psychic damage.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 8,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 12f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 1f,
            effectDuration = 30f,
            tickInterval = 6f
        });

        var clarityOfThought = CreateAbility("ClarityOfThought", new AbilityData
        {
            abilityName = "Clarity of Thought",
            description = "Sharpens an ally's mental focus, greatly enhancing magical recovery.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 3f,
            cooldownDuration = 60f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0f,
            effectDuration = 300f,
            statModifier = new StatModifier { stat = StatType.Intelligence, flatBonus = 20 }
        });

        var runeOfEnthrallment = CreateAbility("RuneOfEnthrallment", new AbilityData
        {
            abilityName = "Rune of Enthrallment",
            description = "Inscribes a protective rune that absorbs incoming damage.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Friendly,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 2f,
            cooldownDuration = 45f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Stamina, flatBonus = 10 }
        });

        var cajolingMurmur = CreateAbility("CajolingMurmur", new AbilityData
        {
            abilityName = "Cajoling Murmur",
            description = "A subtle enchantment that dulls the target's reflexes and speed.",
            effectType = EffectType.Debuff,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 25,
            castTime = 3f,
            cooldownDuration = 30f,
            range = 30f,
            scalingStat = StatType.Intelligence,
            scalingRatio = 0f,
            effectDuration = 36f,
            statModifier = new StatModifier { stat = StatType.Dexterity, flatBonus = -15 }
        });

        var captivation = CreateAbility("Captivation", new AbilityData
        {
            abilityName = "Captivation",
            description = "Overwhelms the target's mind, bending their will to the caster's command.",
            effectType = EffectType.Debuff,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 40,
            castTime = 5f,
            cooldownDuration = 60f,
            range = 30f,
            scalingStat = StatType.Charisma,
            scalingRatio = 0f,
            effectDuration = 24f,
            statModifier = new StatModifier { stat = StatType.Intelligence, flatBonus = -20 }
        });

        WireClassAbilities("Enchanter", new[] { suffocatingWhisper, languish, clarityOfThought, runeOfEnthrallment, cajolingMurmur, captivation });

        // ── Beastlord Abilities (5) ───────────────────────────────
        var rendingClaw = CreateAbility("RendingClaw", new AbilityData
        {
            abilityName = "Rending Claw",
            description = "Rakes the target with primal ferocity, mimicking a wild predator.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 20,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 12,
            castTime = 0f,
            cooldownDuration = 6f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1f
        });

        var savageMauling = CreateAbility("SavageMauling", new AbilityData
        {
            abilityName = "Savage Mauling",
            description = "Unleashes a brutal flurry of strikes channeling bestial fury.",
            effectType = EffectType.DirectDamage,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 38,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Endurance,
            enduranceCost = 22,
            castTime = 0f,
            cooldownDuration = 12f,
            range = 3f,
            scalingStat = StatType.Strength,
            scalingRatio = 1.2f
        });

        var spiritualPrey = CreateAbility("SpiritualPrey", new AbilityData
        {
            abilityName = "Spiritual Prey",
            description = "Calls upon predatory spirits to poison the target over time.",
            effectType = EffectType.DoT,
            targetType = AbilityTargetType.Hostile,
            baseAmount = 10,
            damageType = ResistType.Poison,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 1.5f,
            cooldownDuration = 12f,
            range = 30f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 24f,
            tickInterval = 6f
        });

        var feralgia = CreateAbility("Feralgia", new AbilityData
        {
            abilityName = "Feralgia",
            description = "Taps into primal rage, heightening combat instincts.",
            effectType = EffectType.Buff,
            targetType = AbilityTargetType.Self,
            baseAmount = 0,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 15,
            castTime = 0f,
            cooldownDuration = 60f,
            range = 0f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 0f,
            effectDuration = 120f,
            statModifier = new StatModifier { stat = StatType.Strength, flatBonus = 10 }
        });

        var primalMending = CreateAbility("PrimalMending", new AbilityData
        {
            abilityName = "Primal Mending",
            description = "Channels nature spirits to slowly knit wounds over time.",
            effectType = EffectType.HoT,
            targetType = AbilityTargetType.Self,
            baseAmount = 10,
            damageType = ResistType.Magic,
            costType = ResourceCostType.Mana,
            manaCost = 20,
            castTime = 2f,
            cooldownDuration = 20f,
            range = 0f,
            scalingStat = StatType.Wisdom,
            scalingRatio = 1f,
            effectDuration = 24f,
            tickInterval = 6f
        });

        WireClassAbilities("Beastlord", new[] { rendingClaw, savageMauling, spiritualPrey, feralgia, primalMending });

        // ── Create AbilityDatabase ──────────────────────────────
        var allAbilities = new AbilityDefinition[]
        {
            // Wizard (6)
            magicMissile, fireball, iceComet, shieldOfFire, cinderburst, rimeOfAnguish,
            // Warrior (5)
            kick, bash, taunt, ironbarkStance, sunderingStrike,
            // Cleric (6)
            minorHeal, heal, holyStrike, celestialRemedy, ardentGuard, yaulpOfResolve,
            // Paladin (5)
            brilliantConviction, resoluteStand, hallowedTouch, consecratedThorn, lightOfRetribution,
            // Shadow Knight (6)
            abyssalCleave, dreadfulPresence, siphonVitae, festeringCaress, cloakOfTheCondemned, spurnTheLiving,
            // Ranger (5)
            thornstrike, heartseekerArrow, falconsFlame, briarEmbrace, sylvanMending,
            // Druid (6)
            driftingEmber, creepingFrostveil, verdantSurge, renewalOfTheGrove, skinOfTheBriar, tempestOfAsh,
            // Shaman (6)
            venomOfTheFang, malaiseOfWithering, spiritSuccor, torpidBalm, turgursLament, spectralFist,
            // Monk (5)
            crescentHeel, tigersLashing, shatterPalm, vigilOfTheTranquil, mendSinew,
            // Rogue (5)
            laceration, hemorrhagicPierce, assassination, envenomedBlade, evade,
            // Berserker (5)
            recklessChop, frenzyOfTheAncients, headlongFury, bloodFrenzy, volleyOfAxes,
            // Bard (6)
            chantOfFlame, psalmOfWarmth, verseOfCourage, kelinsLucidRefrain, dirgeOfTheHollow, bladeFlourish,
            // Necromancer (6)
            igniteMarrow, cessationOfLife, boilBlood, darkPact, shroudOfUnlife, invokeDread,
            // Magician (5)
            burnout, shockOfFiresteel, boltOfMoltenSlag, elementalCarapace, summonedFroststone,
            // Enchanter (6)
            suffocatingWhisper, languish, clarityOfThought, runeOfEnthrallment, cajolingMurmur, captivation,
            // Beastlord (5)
            rendingClaw, savageMauling, spiritualPrey, feralgia, primalMending
        };
        CreateAbilityDatabase(allAbilities);

        // ── Create ClassDatabase ────────────────────────────────
        CreateClassDatabase();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[CreateAbilityAssets] All {allAbilities.Length} ability assets created, databases built, all 16 classes wired.");
    }

    // ── Helper Struct ──────────────────────────────────────────

    private struct AbilityData
    {
        public string abilityName, description;
        public EffectType effectType;
        public AbilityTargetType targetType;
        public int baseAmount;
        public ResistType damageType;
        public ResourceCostType costType;
        public int manaCost, enduranceCost;
        public float castTime, cooldownDuration, range;
        public StatType scalingStat;
        public float scalingRatio;
        public float effectDuration, tickInterval;
        public StatModifier statModifier;
    }

    private static AbilityDefinition CreateAbility(string fileName, AbilityData data)
    {
        var path = AbilityPath + fileName + ".asset";
        var existing = AssetDatabase.LoadAssetAtPath<AbilityDefinition>(path);
        if (existing != null)
        {
            Debug.Log($"[CreateAbilityAssets] {fileName} already exists, updating.");
            ApplyData(existing, data);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        var asset = ScriptableObject.CreateInstance<AbilityDefinition>();
        ApplyData(asset, data);
        AssetDatabase.CreateAsset(asset, path);
        Debug.Log($"[CreateAbilityAssets] Created {fileName}");
        return asset;
    }

    private static void ApplyData(AbilityDefinition asset, AbilityData data)
    {
        asset.abilityName = data.abilityName;
        asset.description = data.description;
        asset.effectType = data.effectType;
        asset.targetType = data.targetType;
        asset.baseAmount = data.baseAmount;
        asset.damageType = data.damageType;
        asset.costType = data.costType;
        asset.manaCost = data.manaCost;
        asset.enduranceCost = data.enduranceCost;
        asset.castTime = data.castTime;
        asset.cooldownDuration = data.cooldownDuration;
        asset.range = data.range;
        asset.scalingStat = data.scalingStat;
        asset.scalingRatio = data.scalingRatio;
        asset.effectDuration = data.effectDuration;
        asset.tickInterval = data.tickInterval;
        asset.statModifier = data.statModifier;
    }

    private static void CreateAbilityDatabase(AbilityDefinition[] allAbilities)
    {
        var dbPath = "Assets/_Project/ScriptableObjects/Definitions/Config/AbilityDatabase.asset";
        var existing = AssetDatabase.LoadAssetAtPath<AbilityDatabase>(dbPath);
        if (existing != null)
        {
            existing.abilities = allAbilities;
            EditorUtility.SetDirty(existing);
            Debug.Log($"[CreateAbilityAssets] Updated AbilityDatabase with {allAbilities.Length} abilities.");
            return;
        }

        var db = ScriptableObject.CreateInstance<AbilityDatabase>();
        db.abilities = allAbilities;
        AssetDatabase.CreateAsset(db, dbPath);
        Debug.Log($"[CreateAbilityAssets] Created AbilityDatabase with {allAbilities.Length} abilities.");
    }

    private static void CreateClassDatabase()
    {
        var dbPath = "Assets/_Project/ScriptableObjects/Definitions/Config/ClassDatabase.asset";

        // Find all ClassDefinition assets
        var guids = AssetDatabase.FindAssets("t:ClassDefinition",
            new[] { "Assets/_Project/ScriptableObjects/Definitions/Classes" });

        var classDefs = new ClassDefinition[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[i]);
            classDefs[i] = AssetDatabase.LoadAssetAtPath<ClassDefinition>(path);
        }

        var existing = AssetDatabase.LoadAssetAtPath<ClassDatabase>(dbPath);
        if (existing != null)
        {
            existing.classes = classDefs;
            EditorUtility.SetDirty(existing);
            Debug.Log($"[CreateAbilityAssets] Updated ClassDatabase with {classDefs.Length} classes.");
            return;
        }

        var db = ScriptableObject.CreateInstance<ClassDatabase>();
        db.classes = classDefs;
        AssetDatabase.CreateAsset(db, dbPath);
        Debug.Log($"[CreateAbilityAssets] Created ClassDatabase with {classDefs.Length} classes.");
    }

    private static void WireClassAbilities(string className, AbilityDefinition[] abilities)
    {
        var path = ClassPath + className + ".asset";
        var classDef = AssetDatabase.LoadAssetAtPath<ClassDefinition>(path);
        if (classDef == null)
        {
            Debug.LogWarning($"[CreateAbilityAssets] ClassDefinition not found: {path}");
            return;
        }

        classDef.startingAbilities = abilities;
        EditorUtility.SetDirty(classDef);
        Debug.Log($"[CreateAbilityAssets] Wired {abilities.Length} abilities to {className}");
    }
}
