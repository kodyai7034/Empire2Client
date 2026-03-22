using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    /// <summary>Server → Client: current weather state for a zone.</summary>
    public struct WeatherSyncMessage : NetworkMessage
    {
        public int zoneId;
        public WeatherType currentWeather;
        public WeatherType nextWeather;
        public float transitionProgress;
        public bool isTransitioning;
        public float transitionDuration; // total seconds for transition (for client-side interpolation)
        public float moveSpeedMultiplier; // 1.0 = normal, <1.0 = slower (rain, snow)
    }
}
