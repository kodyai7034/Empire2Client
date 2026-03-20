using UnityEngine;
using UnityEngine.EventSystems;

namespace Empire2.Client.UI.Core
{
    /// <summary>
    /// Attach to a corner/edge region. Resizes the parent UIPanel.
    /// </summary>
    public class UIResizeHandle : MonoBehaviour, IDragHandler, IPointerDownHandler
    {
        private UIPanel panel;

        private void Awake()
        {
            panel = GetComponentInParent<UIPanel>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            panel?.BringToFront();
        }

        public void OnDrag(PointerEventData eventData)
        {
            panel?.OnResize(eventData.delta);
        }
    }
}
