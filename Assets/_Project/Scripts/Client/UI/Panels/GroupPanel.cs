using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.Shared.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Group member list panel. Shows when in a group, hides when not.
    /// Displays up to 6 member entries: name, level, class, HP bar, mana bar.
    /// Leader marked with "(L)" suffix. Right-click for kick/promote (leader only).
    /// Leave/Disband buttons at bottom.
    /// </summary>
    public class GroupPanel : UIPanel
    {
        [Header("Group Panel")]
        [SerializeField] private Transform memberContainer;
        [SerializeField] private GameObject memberEntryPrefab;
        [SerializeField] private Button leaveButton;
        [SerializeField] private Button disbandButton;

        private GroupMemberEntryUI[] memberEntries;
        private const int MaxMembers = GroupConstants.MaxGroupSize;

        protected override void Awake()
        {
            base.Awake();

            // Subscribe in Awake (not Start) — Start doesn't run on inactive GameObjects
            var service = ClientGroupService.Instance;
            if (service != null)
            {
                service.OnGroupUpdated += RefreshAll;
                service.OnGroupDisbanded += OnDisbanded;
            }

            if (leaveButton != null)
                leaveButton.onClick.AddListener(OnLeaveClicked);
            if (disbandButton != null)
                disbandButton.onClick.AddListener(OnDisbandClicked);

            gameObject.SetActive(false);
        }

        protected override void Start()
        {
            base.Start();
        }

        protected override void OnDestroy()
        {
            var service = ClientGroupService.Instance;
            if (service != null)
            {
                service.OnGroupUpdated -= RefreshAll;
                service.OnGroupDisbanded -= OnDisbanded;
            }
            base.OnDestroy();
        }

        private void RefreshAll()
        {
            var service = ClientGroupService.Instance;
            if (service == null || !service.IsInGroup)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            EnsureEntries();

            var members = service.Members;
            bool localIsLeader = false;
            uint localNetId = service.LocalPlayerNetId;

            for (int i = 0; i < MaxMembers; i++)
            {
                if (i < members.Length)
                {
                    memberEntries[i].gameObject.SetActive(true);
                    memberEntries[i].SetData(members[i]);

                    if (members[i].NetId == localNetId && members[i].Role == GroupRole.Leader)
                        localIsLeader = true;
                }
                else
                {
                    memberEntries[i].gameObject.SetActive(false);
                }
            }

            // Show disband only for leader
            if (disbandButton != null)
                disbandButton.gameObject.SetActive(localIsLeader);
        }

        private void OnDisbanded()
        {
            gameObject.SetActive(false);
        }

        private void EnsureEntries()
        {
            if (memberEntries != null) return;
            if (memberContainer == null || memberEntryPrefab == null) return;

            memberEntries = new GroupMemberEntryUI[MaxMembers];
            for (int i = 0; i < MaxMembers; i++)
            {
                var obj = Instantiate(memberEntryPrefab, memberContainer);
                obj.name = $"MemberEntry_{i}";
                var entry = obj.GetComponent<GroupMemberEntryUI>();
                if (entry == null) entry = obj.AddComponent<GroupMemberEntryUI>();
                memberEntries[i] = entry;
                obj.SetActive(false);
            }
        }

        private void OnLeaveClicked()
        {
            ClientGroupService.Instance?.LeaveGroup();
        }

        private void OnDisbandClicked()
        {
            ClientGroupService.Instance?.DisbandGroup();
        }
    }

    /// <summary>
    /// UI component for a single group member entry.
    /// Shows name, level, class, HP bar, mana bar.
    /// </summary>
    public class GroupMemberEntryUI : MonoBehaviour
    {
        [SerializeField] private Text nameText;
        [SerializeField] private Slider hpBar;
        [SerializeField] private Slider manaBar;
        [SerializeField] private Text hpText;
        [SerializeField] private Text manaText;

        private uint memberNetId;

        public void SetData(GroupMemberData data)
        {
            memberNetId = data.NetId;

            if (nameText != null)
            {
                string rolePrefix = data.Role == GroupRole.Leader ? "(L) " : "";
                nameText.text = $"{rolePrefix}{data.Name} Lv{data.Level} {data.ClassType}";

                // Grey out dead members
                nameText.color = data.CurrentHP <= 0 ? Color.grey : Color.white;
            }

            if (hpBar != null && data.MaxHP > 0)
                hpBar.value = (float)data.CurrentHP / data.MaxHP;

            if (manaBar != null && data.MaxMana > 0)
                manaBar.value = (float)data.CurrentMana / data.MaxMana;

            if (hpText != null)
                hpText.text = $"{data.CurrentHP}/{data.MaxHP}";

            if (manaText != null)
                manaText.text = $"{data.CurrentMana}/{data.MaxMana}";
        }

        public uint GetMemberNetId() => memberNetId;
    }
}
