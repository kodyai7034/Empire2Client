using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Empire2.Client.UI.Core
{
    /// <summary>
    /// Manages all UI panels. Handles panel registry, layout save/load, and panel creation.
    /// Place on a persistent GameObject in the World scene.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        private readonly Dictionary<string, UIPanel> panels = new();
        private string LayoutPath => Path.Combine(Application.persistentDataPath, "ui_layout.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // Replace old instance — destroy old UIManager component only (not its gameObject,
                // which may be the old canvas being cleaned up by GameplayUIManager).
                Destroy(Instance);
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // ── Panel registry ──────────────────────────────────────

        public void RegisterPanel(UIPanel panel)
        {
            if (panel == null || string.IsNullOrEmpty(panel.PanelId)) return;

            panels[panel.PanelId] = panel;
            Debug.Log($"[UI] Registered panel: {panel.PanelId}");
        }

        public void UnregisterPanel(UIPanel panel)
        {
            if (panel == null) return;
            panels.Remove(panel.PanelId);
        }

        public UIPanel GetPanel(string panelId)
        {
            return panels.TryGetValue(panelId, out var panel) ? panel : null;
        }

        public void ShowPanel(string panelId)
        {
            GetPanel(panelId)?.Show();
        }

        public void HidePanel(string panelId)
        {
            GetPanel(panelId)?.Hide();
        }

        public void TogglePanel(string panelId)
        {
            var panel = GetPanel(panelId);
            if (panel == null) return;

            if (panel.gameObject.activeSelf)
                panel.Hide();
            else
                panel.Show();
        }

        // ── Layout persistence ──────────────────────────────────

        public void SaveLayout()
        {
            var layout = new UILayout();
            foreach (var kvp in panels)
            {
                layout.panelStates.Add(kvp.Value.GetState());
            }

            var json = JsonUtility.ToJson(layout, true);
            File.WriteAllText(LayoutPath, json);
            Debug.Log($"[UI] Layout saved to {LayoutPath}");
        }

        public void LoadLayout()
        {
            if (!File.Exists(LayoutPath))
            {
                Debug.Log("[UI] No saved layout found, using defaults.");
                return;
            }

            var json = File.ReadAllText(LayoutPath);
            var layout = JsonUtility.FromJson<UILayout>(json);

            foreach (var state in layout.panelStates)
            {
                if (panels.TryGetValue(state.panelId, out var panel))
                {
                    panel.ApplyState(state);
                }
            }

            Debug.Log("[UI] Layout loaded.");
        }

        public void ResetLayout()
        {
            if (File.Exists(LayoutPath))
                File.Delete(LayoutPath);

            Debug.Log("[UI] Layout reset to defaults.");
        }
    }

    [Serializable]
    public class UILayout
    {
        public List<UIPanelState> panelStates = new();
    }
}
