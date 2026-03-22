using Empire2.Shared.Data;

namespace Empire2.Shared.Events
{
    // ── Combat Events ───────────────────────────────────────────

    /// <summary>An entity took damage.</summary>
    public readonly struct EntityDamagedEvent
    {
        public readonly uint AttackerNetId;
        public readonly uint TargetNetId;
        public readonly int Amount;
        public readonly ResistType DamageType;

        public EntityDamagedEvent(uint attackerNetId, uint targetNetId, int amount, ResistType damageType)
        {
            AttackerNetId = attackerNetId;
            TargetNetId = targetNetId;
            Amount = amount;
            DamageType = damageType;
        }
    }

    /// <summary>An entity died (HP reached 0).</summary>
    public readonly struct EntityDiedEvent
    {
        public readonly uint EntityNetId;
        public readonly uint KillerNetId;

        public EntityDiedEvent(uint entityNetId, uint killerNetId)
        {
            EntityNetId = entityNetId;
            KillerNetId = killerNetId;
        }
    }

    /// <summary>An entity's resource (HP, Mana, Endurance) changed value.</summary>
    public readonly struct ResourceChangedEvent
    {
        public readonly uint EntityNetId;
        public readonly ResourceType ResourceType;
        public readonly int OldValue;
        public readonly int NewValue;
        public readonly int MaxValue;

        public ResourceChangedEvent(uint entityNetId, ResourceType resourceType, int oldValue, int newValue, int maxValue)
        {
            EntityNetId = entityNetId;
            ResourceType = resourceType;
            OldValue = oldValue;
            NewValue = newValue;
            MaxValue = maxValue;
        }
    }

    /// <summary>An entity leveled up.</summary>
    public readonly struct LevelUpEvent
    {
        public readonly uint EntityNetId;
        public readonly int OldLevel;
        public readonly int NewLevel;

        public LevelUpEvent(uint entityNetId, int oldLevel, int newLevel)
        {
            EntityNetId = entityNetId;
            OldLevel = oldLevel;
            NewLevel = newLevel;
        }
    }

    // ── Targeting Events ────────────────────────────────────────

    /// <summary>A player selected a target.</summary>
    public readonly struct EntityTargetedEvent
    {
        public readonly uint PlayerNetId;
        public readonly uint TargetNetId;

        public EntityTargetedEvent(uint playerNetId, uint targetNetId)
        {
            PlayerNetId = playerNetId;
            TargetNetId = targetNetId;
        }
    }

    /// <summary>A player cleared their target.</summary>
    public readonly struct EntityTargetClearedEvent
    {
        public readonly uint PlayerNetId;

        public EntityTargetClearedEvent(uint playerNetId)
        {
            PlayerNetId = playerNetId;
        }
    }

    // ── System Events ───────────────────────────────────────────

    /// <summary>A system message to display in chat (level up, zone entry, announcements).</summary>
    // ── State Events ──────────────────────────────────────────

    /// <summary>An entity's state changed (player or NPC). Uses int for state values to support different enums.</summary>
    public readonly struct StateChangedEvent
    {
        public readonly uint EntityNetId;
        public readonly int OldState;
        public readonly int NewState;

        public StateChangedEvent(uint entityNetId, int oldState, int newState)
        {
            EntityNetId = entityNetId;
            OldState = oldState;
            NewState = newState;
        }
    }

    // ── Ability Events ───────────────────────────────────────────

    /// <summary>A spell cast has started (cast bar should appear).</summary>
    public readonly struct SpellCastStartEvent
    {
        public readonly uint CasterNetId;
        public readonly string AbilityName;
        public readonly float CastTime;
        public readonly uint TargetNetId;

        public SpellCastStartEvent(uint casterNetId, string abilityName, float castTime, uint targetNetId)
        {
            CasterNetId = casterNetId;
            AbilityName = abilityName;
            CastTime = castTime;
            TargetNetId = targetNetId;
        }
    }

    /// <summary>A spell cast completed successfully.</summary>
    public readonly struct SpellCastCompleteEvent
    {
        public readonly uint CasterNetId;
        public readonly string AbilityName;
        public readonly uint TargetNetId;

        public SpellCastCompleteEvent(uint casterNetId, string abilityName, uint targetNetId)
        {
            CasterNetId = casterNetId;
            AbilityName = abilityName;
            TargetNetId = targetNetId;
        }
    }

    /// <summary>A spell cast was interrupted (stun, death, movement).</summary>
    public readonly struct SpellInterruptedEvent
    {
        public readonly uint CasterNetId;
        public readonly string AbilityName;

        public SpellInterruptedEvent(uint casterNetId, string abilityName)
        {
            CasterNetId = casterNetId;
            AbilityName = abilityName;
        }
    }

    /// <summary>A spell was fully or partially resisted.</summary>
    public readonly struct SpellResistedEvent
    {
        public readonly uint CasterNetId;
        public readonly uint TargetNetId;
        public readonly string AbilityName;
        public readonly ResistType ResistType;
        public readonly bool FullResist;

        public SpellResistedEvent(uint casterNetId, uint targetNetId, string abilityName, ResistType resistType, bool fullResist)
        {
            CasterNetId = casterNetId;
            TargetNetId = targetNetId;
            AbilityName = abilityName;
            ResistType = resistType;
            FullResist = fullResist;
        }
    }

    /// <summary>An active effect was applied to an entity.</summary>
    public readonly struct EffectAppliedEvent
    {
        public readonly uint TargetNetId;
        public readonly EffectType EffectType;
        public readonly string AbilityName;
        public readonly float Duration;

        public EffectAppliedEvent(uint targetNetId, EffectType effectType, string abilityName, float duration)
        {
            TargetNetId = targetNetId;
            EffectType = effectType;
            AbilityName = abilityName;
            Duration = duration;
        }
    }

    /// <summary>An active effect expired or was removed from an entity.</summary>
    public readonly struct EffectExpiredEvent
    {
        public readonly uint TargetNetId;
        public readonly string AbilityName;

        public EffectExpiredEvent(uint targetNetId, string abilityName)
        {
            TargetNetId = targetNetId;
            AbilityName = abilityName;
        }
    }

    /// <summary>A cooldown started on an ability slot (sent to client for UI).</summary>
    public readonly struct CooldownStartedEvent
    {
        public readonly int AbilityIndex;
        public readonly float Duration;

        public CooldownStartedEvent(int abilityIndex, float duration)
        {
            AbilityIndex = abilityIndex;
            Duration = duration;
        }
    }

    // ── Threat Events ────────────────────────────────────────────

    /// <summary>
    /// Generic threat generation event. Published by any system that generates threat
    /// (damage, healing, buffs, proximity, etc.). Mobs subscribe and decide if they care.
    /// This is the single event type for ALL threat sources — extensible without code changes.
    /// </summary>
    public readonly struct ThreatGeneratedEvent
    {
        /// <summary>Who generated the threat (player netId).</summary>
        public readonly uint SourceNetId;
        /// <summary>Amount of threat to add.</summary>
        public readonly float Amount;
        /// <summary>If non-zero, only apply to this specific mob. If zero, apply to all engaged mobs.</summary>
        public readonly uint TargetMobNetId;

        public ThreatGeneratedEvent(uint sourceNetId, float amount, uint targetMobNetId = 0)
        {
            SourceNetId = sourceNetId;
            Amount = amount;
            TargetMobNetId = targetMobNetId;
        }
    }

    // ── System Events ───────────────────────────────────────────

    public readonly struct SystemMessageEvent
    {
        public readonly string Text;
        public readonly ChatChannel Channel;

        public SystemMessageEvent(string text, ChatChannel channel = ChatChannel.System)
        {
            Text = text;
            Channel = channel;
        }
    }

    // ── Auth Events ────────────────────────────────────────────

    /// <summary>Published when authentication succeeds. Replaces AuthCallbacks.OnAuthSuccess.</summary>
    public readonly struct AuthSucceededEvent
    {
        public readonly string Message;
        public AuthSucceededEvent(string message) { Message = message; }
    }

    /// <summary>Published when authentication fails. Replaces AuthCallbacks.OnAuthFailed.</summary>
    public readonly struct AuthFailedEvent
    {
        public readonly string Message;
        public AuthFailedEvent(string message) { Message = message; }
    }

    // ── Quest Events ──────────────────────────────────────────

    /// <summary>Published when a quest objective progresses.</summary>
    public readonly struct QuestProgressEvent
    {
        public readonly uint PlayerNetId;
        public readonly int QuestId;
        public readonly int ObjectiveIndex;
        public readonly int NewProgress;
        public readonly int RequiredCount;

        public QuestProgressEvent(uint playerNetId, int questId, int objectiveIndex, int newProgress, int requiredCount)
        {
            PlayerNetId = playerNetId;
            QuestId = questId;
            ObjectiveIndex = objectiveIndex;
            NewProgress = newProgress;
            RequiredCount = requiredCount;
        }
    }

    /// <summary>Published when all objectives for a quest are completed.</summary>
    public readonly struct QuestCompletedEvent
    {
        public readonly uint PlayerNetId;
        public readonly int QuestId;

        public QuestCompletedEvent(uint playerNetId, int questId)
        {
            PlayerNetId = playerNetId;
            QuestId = questId;
        }
    }

    // ── Zone Events ─────────────────────────────────────────────

    /// <summary>Published on client when a zone transition starts (show loading screen).</summary>
    public readonly struct ZoneTransitionStartEvent
    {
        public readonly string ZoneName;
        public ZoneTransitionStartEvent(string zoneName) { ZoneName = zoneName; }
    }

    /// <summary>Published on client when a zone transition completes (hide loading screen).</summary>
    public readonly struct ZoneTransitionCompleteEvent
    {
        public readonly string ZoneName;
        public ZoneTransitionCompleteEvent(string zoneName) { ZoneName = zoneName; }
    }

    /// <summary>Published by ZoneLine when a player enters a zone boundary. ZoneManager subscribes.</summary>
    public readonly struct ZoneTransitionRequestEvent
    {
        public readonly int ConnectionId;
        public readonly int DestinationZoneId;
        public readonly float DestPosX, DestPosY, DestPosZ;
        public readonly float DestinationRotation;

        public ZoneTransitionRequestEvent(int connectionId, int destinationZoneId, float destPosX, float destPosY, float destPosZ, float destinationRotation)
        {
            ConnectionId = connectionId;
            DestinationZoneId = destinationZoneId;
            DestPosX = destPosX;
            DestPosY = destPosY;
            DestPosZ = destPosZ;
            DestinationRotation = destinationRotation;
        }
    }

    // ── Weather Events ────────────────────────────────────────────

    /// <summary>
    /// Published by ZoneWeatherManager (server) when weather changes in a zone.
    /// MobController subscribes for aggro multiplier. Server sets player SyncVars for speed.
    /// </summary>
    public readonly struct ZoneWeatherChangedEvent
    {
        public readonly int ZoneId;
        public readonly WeatherType WeatherType;
        public readonly float AggroRangeMultiplier;
        public readonly float MoveSpeedMultiplier;

        public ZoneWeatherChangedEvent(int zoneId, WeatherType weatherType, float aggroRangeMultiplier, float moveSpeedMultiplier)
        {
            ZoneId = zoneId;
            WeatherType = weatherType;
            AggroRangeMultiplier = aggroRangeMultiplier;
            MoveSpeedMultiplier = moveSpeedMultiplier;
        }
    }

    // ── Client Lifecycle Events ─────────────────────────────────

    /// <summary>
    /// Published client-side when the local player is spawned and ready.
    /// Carries the GameObject directly so subscribers don't need Mirror to resolve the reference.
    /// </summary>
    public readonly struct LocalPlayerSpawnedEvent
    {
        public readonly UnityEngine.GameObject PlayerObject;

        public LocalPlayerSpawnedEvent(UnityEngine.GameObject playerObject)
        {
            PlayerObject = playerObject;
        }
    }

    // ── Server Tick Event ────────────────────────────────────────

    /// <summary>
    /// Published by ServerTickManager at a configurable rate (default 10Hz).
    /// All server game logic subscribes to this instead of using Update().
    /// </summary>
    public readonly struct ServerTickEvent
    {
        /// <summary>Actual elapsed time since last tick (use instead of Time.deltaTime).</summary>
        public readonly float DeltaTime;
        /// <summary>Monotonic tick counter (useful for "every Nth tick" patterns).</summary>
        public readonly uint TickCount;

        public ServerTickEvent(float deltaTime, uint tickCount)
        {
            DeltaTime = deltaTime;
            TickCount = tickCount;
        }
    }

    // ── Item Events ──────────────────────────────────────────────

    /// <summary>A player looted an item from a corpse.</summary>
    public readonly struct ItemLootedEvent
    {
        public readonly uint PlayerNetId;
        public readonly int ItemId;
        public readonly int Count;

        public ItemLootedEvent(uint playerNetId, int itemId, int count)
        {
            PlayerNetId = playerNetId;
            ItemId = itemId;
            Count = count;
        }
    }

    /// <summary>A player equipped an item.</summary>
    public readonly struct ItemEquippedEvent
    {
        public readonly uint PlayerNetId;
        public readonly int ItemId;
        public readonly EquipSlot Slot;

        public ItemEquippedEvent(uint playerNetId, int itemId, EquipSlot slot)
        {
            PlayerNetId = playerNetId;
            ItemId = itemId;
            Slot = slot;
        }
    }

    /// <summary>A player unequipped an item.</summary>
    public readonly struct ItemUnequippedEvent
    {
        public readonly uint PlayerNetId;
        public readonly int ItemId;
        public readonly EquipSlot Slot;

        public ItemUnequippedEvent(uint playerNetId, int itemId, EquipSlot slot)
        {
            PlayerNetId = playerNetId;
            ItemId = itemId;
            Slot = slot;
        }
    }

    /// <summary>A player consumed a consumable item.</summary>
    public readonly struct ItemConsumedEvent
    {
        public readonly uint PlayerNetId;
        public readonly int ItemId;

        public ItemConsumedEvent(uint playerNetId, int itemId)
        {
            PlayerNetId = playerNetId;
            ItemId = itemId;
        }
    }

    /// <summary>A player destroyed an item from inventory.</summary>
    public readonly struct ItemDestroyedEvent
    {
        public readonly uint PlayerNetId;
        public readonly int ItemId;
        public readonly int SlotIndex;

        public ItemDestroyedEvent(uint playerNetId, int itemId, int slotIndex)
        {
            PlayerNetId = playerNetId;
            ItemId = itemId;
            SlotIndex = slotIndex;
        }
    }

    // ── Group Events ─────────────────────────────────────────────

    /// <summary>A new group was created.</summary>
    public readonly struct GroupFormedEvent
    {
        public readonly int GroupId;
        public readonly uint LeaderNetId;

        public GroupFormedEvent(int groupId, uint leaderNetId)
        {
            GroupId = groupId;
            LeaderNetId = leaderNetId;
        }
    }

    /// <summary>A group was disbanded.</summary>
    public readonly struct GroupDisbandedEvent
    {
        public readonly int GroupId;

        public GroupDisbandedEvent(int groupId)
        {
            GroupId = groupId;
        }
    }

    /// <summary>A player joined a group.</summary>
    public readonly struct GroupMemberJoinedEvent
    {
        public readonly int GroupId;
        public readonly uint MemberNetId;

        public GroupMemberJoinedEvent(int groupId, uint memberNetId)
        {
            GroupId = groupId;
            MemberNetId = memberNetId;
        }
    }

    /// <summary>A player left a group (voluntarily, kicked, or disconnected).</summary>
    public readonly struct GroupMemberLeftEvent
    {
        public readonly int GroupId;
        public readonly uint MemberNetId;

        public GroupMemberLeftEvent(int groupId, uint memberNetId)
        {
            GroupId = groupId;
            MemberNetId = memberNetId;
        }
    }

    /// <summary>Group leadership changed.</summary>
    public readonly struct GroupLeaderChangedEvent
    {
        public readonly int GroupId;
        public readonly uint OldLeaderNetId;
        public readonly uint NewLeaderNetId;

        public GroupLeaderChangedEvent(int groupId, uint oldLeaderNetId, uint newLeaderNetId)
        {
            GroupId = groupId;
            OldLeaderNetId = oldLeaderNetId;
            NewLeaderNetId = newLeaderNetId;
        }
    }

    // ── XP Events ────────────────────────────────────────────────

    /// <summary>
    /// Published when a mob dies instead of directly calling AwardXP.
    /// GroupManager subscribes: if killer is grouped, splits XP; otherwise awards to killer solo.
    /// </summary>
    public readonly struct XPAwardRequestedEvent
    {
        public readonly uint KillerNetId;
        public readonly int MobLevel;
        public readonly int BaseXP;

        public XPAwardRequestedEvent(uint killerNetId, int mobLevel, int baseXP)
        {
            KillerNetId = killerNetId;
            MobLevel = mobLevel;
            BaseXP = baseXP;
        }
    }

    // ── Corpse Events ─────────────────────────────────────────

    /// <summary>A player corpse was created at the death location.</summary>
    public readonly struct PlayerCorpseCreatedEvent
    {
        public readonly uint PlayerNetId;
        public readonly uint CorpseNetId;
        public readonly float DeathPosX, DeathPosY, DeathPosZ;

        public PlayerCorpseCreatedEvent(uint playerNetId, uint corpseNetId, float x, float y, float z)
        {
            PlayerNetId = playerNetId;
            CorpseNetId = corpseNetId;
            DeathPosX = x;
            DeathPosY = y;
            DeathPosZ = z;
        }
    }

    /// <summary>All items recovered from a player corpse.</summary>
    public readonly struct CorpseRecoveredEvent
    {
        public readonly uint PlayerNetId;
        public readonly uint CorpseNetId;

        public CorpseRecoveredEvent(uint playerNetId, uint corpseNetId)
        {
            PlayerNetId = playerNetId;
            CorpseNetId = corpseNetId;
        }
    }

    /// <summary>A player's bind point was updated (via Soulbinder NPC).</summary>
    public readonly struct BindPointChangedEvent
    {
        public readonly uint PlayerNetId;
        public readonly int ZoneId;
        public readonly float PosX, PosY, PosZ;

        public BindPointChangedEvent(uint playerNetId, int zoneId, float x, float y, float z)
        {
            PlayerNetId = playerNetId;
            ZoneId = zoneId;
            PosX = x;
            PosY = y;
            PosZ = z;
        }
    }
}
