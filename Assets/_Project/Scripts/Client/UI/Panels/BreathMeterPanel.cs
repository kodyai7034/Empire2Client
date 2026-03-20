using Empire2.NetworkBehaviours;
using Empire2.Shared.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Breath meter HUD element. Shows when player is submerged.
    /// Hides when breath is full (surfaced). No Mirror dependency.
    /// </summary>
    public class BreathMeterPanel : MonoBehaviour
    {
        [SerializeField] private Slider breathBar;
        [SerializeField] private Text breathText;

        private BreathTracker breathTracker;

        private void Awake()
        {
            EventBus.Subscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
        }

        private void OnLocalPlayerSpawned(LocalPlayerSpawnedEvent evt)
        {
            if (evt.PlayerObject != null)
                breathTracker = evt.PlayerObject.GetComponent<BreathTracker>();
        }

        private void Update()
        {
            if (breathTracker == null) return;

            bool showMeter = breathTracker.breathPercent < 0.99f;
            if (gameObject.activeSelf != showMeter)
                gameObject.SetActive(showMeter);

            if (!showMeter) return;

            if (breathBar != null)
                breathBar.value = breathTracker.breathPercent;

            if (breathText != null)
                breathText.text = $"Breath: {Mathf.RoundToInt(breathTracker.breathPercent * 100)}%";
        }
    }
}
