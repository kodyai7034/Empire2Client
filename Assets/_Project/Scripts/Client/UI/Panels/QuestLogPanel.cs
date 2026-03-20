using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Quest log panel showing active quests with objective progress.
    /// Toggle with 'Q' key. Subscribes to ClientQuestService for state updates.
    /// </summary>
    public class QuestLogPanel : UIPanel
    {
        [Header("Quest Log")]
        [SerializeField] private Transform questListContainer;
        [SerializeField] private Text detailTitle;
        [SerializeField] private Text detailDescription;
        [SerializeField] private Text detailObjectives;
        [SerializeField] private Button abandonButton;

        private int selectedQuestId = -1;

        private void OnEnable()
        {
            var service = ClientQuestService.Instance;
            if (service != null)
                service.OnQuestLogUpdated += RefreshUI;

            if (abandonButton != null)
                abandonButton.onClick.AddListener(OnAbandonClicked);

            RefreshUI();
        }

        private void OnDisable()
        {
            var service = ClientQuestService.Instance;
            if (service != null)
                service.OnQuestLogUpdated -= RefreshUI;

            if (abandonButton != null)
                abandonButton.onClick.RemoveListener(OnAbandonClicked);
        }

        public void TogglePanel()
        {
            gameObject.SetActive(!gameObject.activeSelf);
            if (gameObject.activeSelf)
                RefreshUI();
        }

        private void RefreshUI()
        {
            var service = ClientQuestService.Instance;
            if (service == null) return;

            // Clear existing quest list entries
            if (questListContainer != null)
            {
                for (int i = questListContainer.childCount - 1; i >= 0; i--)
                    Destroy(questListContainer.GetChild(i).gameObject);
            }

            // Populate quest list
            var quests = service.ActiveQuests;
            for (int i = 0; i < quests.Count; i++)
            {
                var questInfo = quests[i];
                CreateQuestListEntry(questInfo);
            }

            // Update detail pane
            if (selectedQuestId >= 0)
            {
                var selected = service.GetActiveQuest(selectedQuestId);
                if (selected.HasValue)
                    ShowQuestDetail(selected.Value);
                else
                    ClearDetail();
            }
            else if (quests.Count > 0)
            {
                selectedQuestId = quests[0].state.questId;
                ShowQuestDetail(quests[0]);
            }
            else
            {
                ClearDetail();
            }
        }

        private void CreateQuestListEntry(QuestSyncInfo info)
        {
            if (questListContainer == null) return;

            var entryObj = new GameObject(info.questName);
            entryObj.transform.SetParent(questListContainer, false);

            var rect = entryObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0f, 24f);

            var btn = entryObj.AddComponent<Button>();
            var btnColors = btn.colors;
            btnColors.normalColor = info.state.questId == selectedQuestId
                ? new Color(0.2f, 0.2f, 0.4f, 0.9f)
                : new Color(0.1f, 0.1f, 0.2f, 0.7f);
            btnColors.highlightedColor = new Color(0.25f, 0.25f, 0.45f, 0.9f);
            btn.colors = btnColors;

            var bg = entryObj.AddComponent<Image>();
            bg.color = btnColors.normalColor;
            btn.targetGraphic = bg;

            var textObj = new GameObject("Text");
            textObj.transform.SetParent(entryObj.transform, false);
            var tRect = textObj.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = new Vector2(6f, 0f);
            tRect.offsetMax = new Vector2(-6f, 0f);

            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 11;
            text.color = IsQuestComplete(info)
                ? new Color(0.4f, 1f, 0.4f)
                : Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            text.text = IsQuestComplete(info)
                ? $"[Done] {info.questName}"
                : info.questName;

            int questId = info.state.questId;
            btn.onClick.AddListener(() => SelectQuest(questId));
        }

        private void SelectQuest(int questId)
        {
            selectedQuestId = questId;
            RefreshUI();
        }

        private void ShowQuestDetail(QuestSyncInfo info)
        {
            if (detailTitle != null)
                detailTitle.text = info.questName;

            if (detailDescription != null)
                detailDescription.text = info.description ?? "";

            if (detailObjectives != null)
            {
                var sb = new System.Text.StringBuilder();
                if (info.objectives != null)
                {
                    for (int i = 0; i < info.objectives.Length; i++)
                    {
                        var obj = info.objectives[i];
                        int progress = (i < info.state.objectiveProgress.Length)
                            ? info.state.objectiveProgress[i] : 0;
                        bool done = progress >= obj.requiredCount;

                        string status = done ? "[X]" : "[ ]";
                        string desc = !string.IsNullOrEmpty(obj.description)
                            ? obj.description
                            : $"{obj.objectiveType} {obj.targetId}";

                        sb.AppendLine($"{status} {desc} ({progress}/{obj.requiredCount})");
                    }
                }
                detailObjectives.text = sb.ToString();
            }

            if (abandonButton != null)
                abandonButton.gameObject.SetActive(true);
        }

        private void ClearDetail()
        {
            selectedQuestId = -1;
            if (detailTitle != null) detailTitle.text = "";
            if (detailDescription != null) detailDescription.text = "No active quests.";
            if (detailObjectives != null) detailObjectives.text = "";
            if (abandonButton != null) abandonButton.gameObject.SetActive(false);
        }

        private void OnAbandonClicked()
        {
            if (selectedQuestId < 0) return;
            ClientQuestService.Instance?.RequestAbandonQuest(selectedQuestId);
        }

        private static bool IsQuestComplete(QuestSyncInfo info)
        {
            if (info.objectives == null || info.state.objectiveProgress == null) return false;
            return info.state.AreAllObjectivesComplete(info.objectives);
        }

    }
}
