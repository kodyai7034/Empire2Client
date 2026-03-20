using Empire2.Shared.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Loading screen shown during zone transitions.
    /// Subscribes to zone transition events via EventBus.
    /// No Mirror dependency.
    /// </summary>
    public class LoadingPanel : MonoBehaviour
    {
        [SerializeField] private Text loadingText;
        [SerializeField] private Text zoneNameText;

        private void Awake()
        {
            EventBus.Subscribe<ZoneTransitionStartEvent>(OnTransitionStart);
            EventBus.Subscribe<ZoneTransitionCompleteEvent>(OnTransitionComplete);
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<ZoneTransitionStartEvent>(OnTransitionStart);
            EventBus.Unsubscribe<ZoneTransitionCompleteEvent>(OnTransitionComplete);
        }

        private void OnTransitionStart(ZoneTransitionStartEvent evt)
        {
            gameObject.SetActive(true);
            if (zoneNameText != null)
                zoneNameText.text = evt.ZoneName ?? "Loading...";
            if (loadingText != null)
                loadingText.text = "Loading zone...";
        }

        private void OnTransitionComplete(ZoneTransitionCompleteEvent evt)
        {
            gameObject.SetActive(false);
        }
    }
}
