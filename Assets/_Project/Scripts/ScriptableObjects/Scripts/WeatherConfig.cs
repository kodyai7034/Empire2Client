using System;
using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [Serializable]
    public struct WeatherEntry
    {
        public WeatherType weatherType;
        [Range(0f, 1f)] public float probability;
        public float minDuration;
        public float maxDuration;
    }

    [Serializable]
    public struct WeatherGameplayEffect
    {
        public WeatherType weatherType;
        [Range(0f, 1f)] public float aggroRangeMultiplier;
        [Range(0f, 1f)] public float moveSpeedMultiplier;
    }

    /// <summary>
    /// Per-zone weather configuration. Data-driven — new weather tables
    /// are created by editing this asset. Zero code changes.
    /// </summary>
    [CreateAssetMenu(fileName = "NewWeatherConfig", menuName = "Empire2/Weather Config")]
    public class WeatherConfig : ScriptableObject
    {
        [Header("Weather Table")]
        public WeatherEntry[] weatherTable;

        [Header("Transition")]
        public float transitionDuration = 30f;

        [Header("Gameplay Effects (optional)")]
        public WeatherGameplayEffect[] gameplayEffects;

        public WeatherGameplayEffect GetEffect(WeatherType type)
        {
            if (gameplayEffects == null) return default;
            foreach (var e in gameplayEffects)
            {
                if (e.weatherType == type) return e;
            }
            return default;
        }
    }
}
