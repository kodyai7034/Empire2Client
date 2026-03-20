using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Modal popup for group invites. Extends UIPanel for consistent UI framework.
    /// Shows inviter name, countdown timer, Accept and Decline buttons.
    /// Auto-hides on timeout.
    /// </summary>
    public class GroupInvitePopup : UIPanel
    {
        [Header("Invite Popup")]
        [SerializeField] private Text inviteText;
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button declineButton;
        [SerializeField] private Slider timerBar;

        private float timeoutDuration;
        private float remainingTime;
        private bool inviteActive;

        protected override void Awake()
        {
            base.Awake();

            // Subscribe in Awake (not Start) — Start doesn't run on inactive GameObjects
            var service = ClientGroupService.Instance;
            if (service != null)
                service.OnInviteReceived += OnInviteReceived;

            if (acceptButton != null)
                acceptButton.onClick.AddListener(OnAcceptClicked);
            if (declineButton != null)
                declineButton.onClick.AddListener(OnDeclineClicked);

            gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            var service = ClientGroupService.Instance;
            if (service != null)
                service.OnInviteReceived -= OnInviteReceived;

            base.OnDestroy();
        }

        private void Update()
        {
            if (!inviteActive) return;

            remainingTime -= Time.deltaTime;
            if (timerBar != null && timeoutDuration > 0)
                timerBar.value = remainingTime / timeoutDuration;

            if (remainingTime <= 0f)
            {
                inviteActive = false;
                gameObject.SetActive(false);
            }
        }

        private void OnInviteReceived(string inviterName, float timeout)
        {
            if (inviteText != null)
                inviteText.text = $"{inviterName} has invited you to a group.";

            timeoutDuration = timeout;
            remainingTime = timeout;
            inviteActive = true;

            if (timerBar != null)
                timerBar.value = 1f;

            gameObject.SetActive(true);
        }

        private void OnAcceptClicked()
        {
            inviteActive = false;
            gameObject.SetActive(false);
            ClientGroupService.Instance?.AcceptInvite();
        }

        private void OnDeclineClicked()
        {
            inviteActive = false;
            gameObject.SetActive(false);
            ClientGroupService.Instance?.DeclineInvite();
        }
    }
}
