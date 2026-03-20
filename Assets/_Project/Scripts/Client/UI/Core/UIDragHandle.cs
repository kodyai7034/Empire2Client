using UnityEngine;
using UnityEngine.EventSystems;

namespace Empire2.Client.UI.Core
{
    /// <summary>
    /// Attach to a title bar or header region. Drags the parent UIPanel.
    /// Also brings the panel to front on pointer down.
    /// </summary>
    public class UIDragHandle : MonoBehaviour, IDragHandler, IPointerDownHandler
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
            panel?.OnDrag(eventData.delta);
        }
    }
}
