namespace Empire2.Shared.Data
{
    /// <summary>
    /// Runtime data for one active effect on an entity.
    /// Tracked server-side, synced to clients for UI display.
    /// </summary>
    public struct ActiveEffect
    {
        public EffectType effectType;
        public string sourceAbilityName;
        public uint casterNetId;
        public int amount;
        public ResistType damageType;
        public StatModifier statModifier;
        public float remainingDuration;
        public float tickInterval;
        public float tickTimer;

        public bool IsExpired => remainingDuration <= 0f;

        public void Tick(float deltaTime)
        {
            remainingDuration -= deltaTime;
            if (tickInterval > 0f)
                tickTimer -= deltaTime;
        }

        public bool ShouldTick()
        {
            if (tickInterval <= 0f) return false;
            if (tickTimer <= 0f)
            {
                tickTimer += tickInterval;
                return true;
            }
            return false;
        }
    }
}
