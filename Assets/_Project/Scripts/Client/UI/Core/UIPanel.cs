using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Empire2.Client.UI.Core
{
    /// <summary>
    /// Base class for all modular UI panels. Provides drag, resize, minimize, close, and bring-to-front.
    /// Attach to a GameObject with a RectTransform. Child classes implement their content logic.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class UIPanel : MonoBehaviour
    {
        [Header("Panel Settings")]
        [SerializeField] private string panelId;
        [SerializeField] private string panelTitle = "Panel";
        [SerializeField] private Vector2 minSize = new Vector2(200, 100);
        [SerializeField] private bool canClose = true;
        [SerializeField] private bool canResize = true;
        [SerializeField] private bool canMinimize = true;

        public string PanelId => panelId;
        public string PanelTitle => panelTitle;
        public bool IsMinimized { get; private set; }

        private RectTransform rectTransform;
        private Vector2 sizeBeforeMinimize;

        public event Action<UIPanel> OnPanelClosed;
        public event Action<UIPanel> OnPanelFocused;

        protected virtual void Awake()
        {
            rectTransform = GetComponent<RectTransform>();

            if (string.IsNullOrEmpty(panelId))
                panelId = gameObject.name;
        }

        protected virtual void Start()
        {
            UIManager.Instance?.RegisterPanel(this);
        }

        protected virtual void OnDestroy()
        {
            UIManager.Instance?.UnregisterPanel(this);
        }

        // ── Public API ──────────────────────────────────────────

        public void Show()
        {
            gameObject.SetActive(true);
            BringToFront();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            OnPanelClosed?.Invoke(this);
        }

        public void ToggleMinimize()
        {
            if (!canMinimize) return;

            if (IsMinimized)
            {
                rectTransform.sizeDelta = sizeBeforeMinimize;
                IsMinimized = false;
                OnRestored();
            }
            else
            {
                sizeBeforeMinimize = rectTransform.sizeDelta;
                rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, 30f);
                IsMinimized = true;
                OnMinimized();
            }
        }

        public void BringToFront()
        {
            transform.SetAsLastSibling();
            OnPanelFocused?.Invoke(this);
        }

        public void Close()
        {
            if (canClose) Hide();
        }

        // ── Drag ────────────────────────────────────────────────

        public void OnDrag(Vector2 delta)
        {
            rectTransform.anchoredPosition += delta;
            ClampToScreen();
        }

        // ── Resize ──────────────────────────────────────────────

        public void OnResize(Vector2 delta)
        {
            if (!canResize || IsMinimized) return;

            var size = rectTransform.sizeDelta;
            size.x = Mathf.Max(minSize.x, size.x + delta.x);
            size.y = Mathf.Max(minSize.y, size.y - delta.y);
            rectTransform.sizeDelta = size;
        }

        // ── Layout save/load ────────────────────────────────────

        public UIPanelState GetState()
        {
            return new UIPanelState
            {
                panelId = panelId,
                anchoredPosition = rectTransform.anchoredPosition,
                size = IsMinimized ? sizeBeforeMinimize : rectTransform.sizeDelta,
                isVisible = gameObject.activeSelf,
                isMinimized = IsMinimized
            };
        }

        public void ApplyState(UIPanelState state)
        {
            rectTransform.anchoredPosition = state.anchoredPosition;
            rectTransform.sizeDelta = state.size;
            gameObject.SetActive(state.isVisible);

            if (state.isMinimized && !IsMinimized)
                ToggleMinimize();
            else if (!state.isMinimized && IsMinimized)
                ToggleMinimize();
        }

        // ── Hooks for subclasses ────────────────────────────────

        protected virtual void OnMinimized() { }
        protected virtual void OnRestored() { }

        // ── Helpers ─────────────────────────────────────────────

        private void ClampToScreen()
        {
            var pos = rectTransform.anchoredPosition;
            var halfW = rectTransform.sizeDelta.x * 0.5f;
            var halfH = rectTransform.sizeDelta.y * 0.5f;

            var parent = rectTransform.parent as RectTransform;
            if (parent == null) return;

            var parentRect = parent.rect;
            pos.x = Mathf.Clamp(pos.x, parentRect.xMin + halfW, parentRect.xMax - halfW);
            pos.y = Mathf.Clamp(pos.y, parentRect.yMin + halfH, parentRect.yMax - halfH);
            rectTransform.anchoredPosition = pos;
        }
    }
}
