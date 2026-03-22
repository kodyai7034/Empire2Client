using System;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side weather service. Owns the WeatherSyncMessage network handler.
    /// Exposes weather state and events for WeatherRenderer and other client systems.
    /// Follows the same service pattern as ClientAuthService, ChatService, etc.
    /// </summary>
    public class ClientWeatherService : MonoBehaviour
    {
        public static ClientWeatherService Instance { get; private set; }

        /// <summary>Fired when weather state changes (new weather or transition update).</summary>
        public event Action<WeatherSyncMessage> OnWeatherChanged;

        /// <summary>Current weather state from the server.</summary>
        public WeatherSyncMessage CurrentWeather { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            NetworkClient.RegisterHandler<WeatherSyncMessage>(OnWeatherSync);
        }

        private void OnDestroy()
        {
            NetworkClient.UnregisterHandler<WeatherSyncMessage>();
            if (Instance == this) Instance = null;
        }

        private void OnWeatherSync(WeatherSyncMessage msg)
        {
            CurrentWeather = msg;
            OnWeatherChanged?.Invoke(msg);
        }
    }
}
