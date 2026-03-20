using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Cast progress bar shown during spell casting.
    /// Hidden by default, appears on SpellCastStart, hides on Complete/Interrupt.
    /// Subscribes to AbilityUIService — no direct EventBus or Mirror dependency.
    /// </summary>
    public class CastBarPanel : UIPanel
    {
        [Header("Cast Bar")]
        [SerializeField] private Text spellNameText;
        [SerializeField] private Slider progressBar;

        private bool isCasting;
        private float castDuration;
        private float castElapsed;

        protected override void Awake()
        {
            base.Awake();

            var svc = AbilityUIService.Instance;
            if (svc != null)
            {
                svc.OnCastStarted += OnCastStarted;
                svc.OnCastCompleted += OnCastCompleted;
                svc.OnCastInterrupted += OnCastInterrupted;
            }
        }

        protected override void OnDestroy()
        {
            var svc = AbilityUIService.Instance;
            if (svc != null)
            {
                svc.OnCastStarted -= OnCastStarted;
                svc.OnCastCompleted -= OnCastCompleted;
                svc.OnCastInterrupted -= OnCastInterrupted;
            }

            base.OnDestroy();
        }

        private void Update()
        {
            if (!isCasting) return;

            castElapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(castElapsed / castDuration);
            if (progressBar != null)
                progressBar.value = progress;
        }

        // ── Event Handlers ─────────────────────────────────────────

        private void OnCastStarted(string abilityName, float castTime)
        {
            isCasting = true;
            castDuration = castTime;
            castElapsed = 0f;

            if (spellNameText != null)
                spellNameText.text = abilityName;
            if (progressBar != null)
                progressBar.value = 0f;

            Show();
        }

        private void OnCastCompleted()
        {
            StopCasting();
        }

        private void OnCastInterrupted(string abilityName)
        {
            StopCasting();
        }

        private void StopCasting()
        {
            isCasting = false;
            Hide();
        }
    }
}
