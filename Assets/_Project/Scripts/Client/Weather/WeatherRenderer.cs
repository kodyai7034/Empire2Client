using System;
using System.Collections;
using Empire2.Client.Services;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client
{
    [Serializable]
    public struct WeatherPreset
    {
        public WeatherType type;
        public GameObject particlePrefab;
        public bool fogEnabled;
        public FogMode fogMode;
        public float fogDensity;
        public Color fogColor;
        [Range(0f, 1f)] public float ambientMultiplier;
        public bool hasLightning;
    }

    /// <summary>
    /// Client-side weather renderer. Subscribes to ClientWeatherService for weather state.
    /// Manages particle systems for rain/snow/storm, adjusts fog and ambient lighting,
    /// and triggers lightning flashes during storms.
    /// Zero Mirror imports — all networking goes through ClientWeatherService.
    /// </summary>
    public class WeatherRenderer : MonoBehaviour
    {
        [Header("Weather Presets")]
        [SerializeField] private WeatherPreset[] presets;

        [Header("References")]
        [SerializeField] private Transform particleParent;

        [Header("Lightning")]
        [SerializeField] private float minLightningInterval = 5f;
        [SerializeField] private float maxLightningInterval = 15f;
        [SerializeField] private float lightningFlashIntensity = 3f;
        [SerializeField] private float lightningFlashDuration = 0.1f;
        [SerializeField] private float lightningFadeDuration = 0.3f;

        // Current state from service
        private WeatherType currentWeather = WeatherType.Clear;
        private WeatherType nextWeather = WeatherType.Clear;
        private float transitionProgress;
        private float transitionDuration;
        private bool isTransitioning;

        // Rendering state
        private GameObject currentParticleInstance;
        private GameObject nextParticleInstance;
        private ParticleSystem currentParticleSystem;
        private ParticleSystem nextParticleSystem;
        private Coroutine lightningCoroutine;

        // Baseline render settings (captured on startup for Clear weather restore)
        private bool baselineFogEnabled;
        private FogMode baselineFogMode;
        private float baselineFogDensity;
        private Color baselineFogColor;
        private Color baselineAmbientLight;

        private void Awake()
        {
            // Capture current render settings as the "Clear" baseline
            baselineFogEnabled = RenderSettings.fog;
            baselineFogMode = RenderSettings.fogMode;
            baselineFogDensity = RenderSettings.fogDensity;
            baselineFogColor = RenderSettings.fogColor;
            baselineAmbientLight = RenderSettings.ambientLight;

            if (particleParent == null)
                particleParent = Camera.main != null ? Camera.main.transform : transform;
        }

        private bool subscribedToService;
        private float serviceRetryTimer;

        private void OnEnable()
        {
            TrySubscribeToService();
        }

        private void OnDisable()
        {
            if (subscribedToService && ClientWeatherService.Instance != null)
                ClientWeatherService.Instance.OnWeatherChanged -= OnWeatherChanged;
            subscribedToService = false;
            StopLightning();
        }

        private void TrySubscribeToService()
        {
            if (subscribedToService) return;
            if (ClientWeatherService.Instance == null) return;
            ClientWeatherService.Instance.OnWeatherChanged += OnWeatherChanged;
            subscribedToService = true;
        }

        private void OnWeatherChanged(WeatherSyncMessage msg)
        {
            bool weatherChanged = msg.currentWeather != currentWeather ||
                                  msg.isTransitioning != isTransitioning;

            currentWeather = msg.currentWeather;
            nextWeather = msg.nextWeather;
            transitionProgress = msg.transitionProgress;
            transitionDuration = msg.transitionDuration;
            isTransitioning = msg.isTransitioning;

            if (weatherChanged)
                ApplyWeatherChange();
        }

        private void Update()
        {
            // Retry service subscription if it wasn't ready at OnEnable (timeout after 10s)
            if (!subscribedToService && serviceRetryTimer < 10f)
            {
                serviceRetryTimer += Time.deltaTime;
                TrySubscribeToService();
                if (!subscribedToService && serviceRetryTimer >= 10f)
                    Debug.LogWarning("[WeatherRenderer] ClientWeatherService not found after 10s — weather visuals disabled.");
            }

            // Re-acquire particle parent if camera changed
            if (particleParent == null && Camera.main != null)
                particleParent = Camera.main.transform;

            if (isTransitioning)
            {
                // Client-side interpolation between server sync messages
                if (transitionDuration > 0f)
                    transitionProgress = Mathf.Clamp01(transitionProgress + Time.deltaTime / transitionDuration);
                UpdateTransition();

                // Complete transition client-side when progress reaches 1
                if (transitionProgress >= 1f)
                {
                    currentWeather = nextWeather;
                    isTransitioning = false;
                    transitionProgress = 0f;
                    ApplyWeatherChange();
                }
            }
        }

        // ── Weather Application ────────────────────────────────

        private void ApplyWeatherChange()
        {
            var currentPreset = GetPreset(currentWeather);

            if (isTransitioning)
            {
                var nextPreset = GetPreset(nextWeather);

                // Clean up old current particles before starting new transition
                // Prevents 3 simultaneous particle systems during rapid transitions
                DestroyParticles(ref currentParticleInstance, ref currentParticleSystem);

                // Promote previous next particles to current (they were fading in)
                currentParticleInstance = nextParticleInstance;
                currentParticleSystem = nextParticleSystem;
                nextParticleInstance = null;
                nextParticleSystem = null;

                // Spawn next weather particles (fading in)
                SpawnNextParticles(nextPreset);

                // Stop lightning during transitions — UpdateTransition overwrites ambient
                // Lightning resumes when transition completes and Storm is the active weather
                StopLightning();
            }
            else
            {
                // Clean transition — apply current weather fully
                DestroyParticles(ref nextParticleInstance, ref nextParticleSystem);
                SpawnCurrentParticles(currentPreset);
                ApplyFogAndLighting(currentPreset, 1f);

                if (currentPreset.hasLightning)
                    StartLightning();
                else
                    StopLightning();
            }
        }

        private void UpdateTransition()
        {
            var currentPreset = GetPreset(currentWeather);
            var nextPreset = GetPreset(nextWeather);

            // Lerp fog and lighting
            float t = transitionProgress;
            LerpFogAndLighting(currentPreset, nextPreset, t);

            // Fade particle emission rates
            if (currentParticleSystem != null)
            {
                var emission = currentParticleSystem.emission;
                emission.rateOverTimeMultiplier = 1f - t;
            }
            if (nextParticleSystem != null)
            {
                var emission = nextParticleSystem.emission;
                emission.rateOverTimeMultiplier = t;
            }
        }

        // ── Fog & Lighting ─────────────────────────────────────

        private void ApplyFogAndLighting(WeatherPreset preset, float intensity)
        {
            RenderSettings.fog = preset.fogEnabled;
            if (preset.fogEnabled)
            {
                RenderSettings.fogMode = preset.fogMode;
                RenderSettings.fogDensity = Mathf.Lerp(baselineFogDensity, preset.fogDensity, intensity);
                RenderSettings.fogColor = Color.Lerp(baselineFogColor, preset.fogColor, intensity);
            }

            float ambientLerp = Mathf.Lerp(1f, preset.ambientMultiplier, intensity);
            RenderSettings.ambientLight = baselineAmbientLight * ambientLerp;
        }

        private void LerpFogAndLighting(WeatherPreset from, WeatherPreset to, float t)
        {
            bool needsFog = from.fogEnabled || to.fogEnabled;
            RenderSettings.fog = needsFog;

            if (needsFog)
            {
                RenderSettings.fogMode = t < 0.5f ? from.fogMode : to.fogMode;
                float fromDensity = from.fogEnabled ? from.fogDensity : baselineFogDensity;
                float toDensity = to.fogEnabled ? to.fogDensity : baselineFogDensity;
                RenderSettings.fogDensity = Mathf.Lerp(fromDensity, toDensity, t);

                Color fromColor = from.fogEnabled ? from.fogColor : baselineFogColor;
                Color toColor = to.fogEnabled ? to.fogColor : baselineFogColor;
                RenderSettings.fogColor = Color.Lerp(fromColor, toColor, t);
            }

            float fromAmbient = from.ambientMultiplier > 0f ? from.ambientMultiplier : 1f;
            float toAmbient = to.ambientMultiplier > 0f ? to.ambientMultiplier : 1f;
            float ambientMul = Mathf.Lerp(fromAmbient, toAmbient, t);
            RenderSettings.ambientLight = baselineAmbientLight * ambientMul;
        }

        // ── Particle Management ────────────────────────────────

        private void SpawnCurrentParticles(WeatherPreset preset)
        {
            DestroyParticles(ref currentParticleInstance, ref currentParticleSystem);

            if (preset.particlePrefab == null || particleParent == null) return;

            currentParticleInstance = Instantiate(preset.particlePrefab, particleParent);
            currentParticleInstance.transform.localPosition = Vector3.up * 10f;
            currentParticleSystem = currentParticleInstance.GetComponent<ParticleSystem>();
        }

        private void SpawnNextParticles(WeatherPreset preset)
        {
            DestroyParticles(ref nextParticleInstance, ref nextParticleSystem);

            if (preset.particlePrefab == null || particleParent == null) return;

            nextParticleInstance = Instantiate(preset.particlePrefab, particleParent);
            nextParticleInstance.transform.localPosition = Vector3.up * 10f;
            nextParticleSystem = nextParticleInstance.GetComponent<ParticleSystem>();

            // Start with zero emission — will ramp up during transition
            if (nextParticleSystem != null)
            {
                var emission = nextParticleSystem.emission;
                emission.rateOverTimeMultiplier = 0f;
            }
        }

        private void DestroyParticles(ref GameObject instance, ref ParticleSystem ps)
        {
            if (instance != null)
            {
                Destroy(instance);
                instance = null;
            }
            ps = null;
        }

        // ── Lightning ──────────────────────────────────────────

        private void StartLightning()
        {
            if (lightningCoroutine != null) return;
            lightningCoroutine = StartCoroutine(LightningLoop());
        }

        private void StopLightning()
        {
            if (lightningCoroutine != null)
            {
                StopCoroutine(lightningCoroutine);
                lightningCoroutine = null;
            }
        }

        private IEnumerator LightningLoop()
        {
            while (true)
            {
                float wait = UnityEngine.Random.Range(minLightningInterval, maxLightningInterval);
                yield return new WaitForSeconds(wait);

                // Flash
                Color stormAmbient = RenderSettings.ambientLight;
                RenderSettings.ambientLight = baselineAmbientLight * lightningFlashIntensity;

                yield return new WaitForSeconds(lightningFlashDuration);

                // Fade back
                float elapsed = 0f;
                Color flashColor = RenderSettings.ambientLight;
                while (elapsed < lightningFadeDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / lightningFadeDuration;
                    RenderSettings.ambientLight = Color.Lerp(flashColor, stormAmbient, t);
                    yield return null;
                }
                RenderSettings.ambientLight = stormAmbient;
            }
        }

        // ── Preset Lookup ──────────────────────────────────────

        private WeatherPreset GetPreset(WeatherType type)
        {
            if (presets != null)
            {
                foreach (var p in presets)
                {
                    if (p.type == type) return p;
                }
            }

            // Default: Clear weather baseline
            return new WeatherPreset
            {
                type = type,
                fogEnabled = false,
                ambientMultiplier = 1f
            };
        }
    }
}
