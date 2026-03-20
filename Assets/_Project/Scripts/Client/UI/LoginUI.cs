using Empire2.Client.Services;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI
{
    /// <summary>
    /// Login and registration UI. Authenticates with Supabase via HTTPS.
    /// Does NOT connect to the game server — that's ServerSelectUI's job.
    /// ClientStateManager transitions to ServerSelect on auth success.
    /// </summary>
    public class LoginUI : MonoBehaviour
    {
        [Header("Login Panel")]
        [SerializeField] private GameObject loginPanel;
        [SerializeField] private InputField loginEmail;
        [SerializeField] private InputField loginPassword;
        [SerializeField] private Button loginButton;
        [SerializeField] private Button showRegisterButton;
        [SerializeField] private Text loginStatus;

        [Header("Register Panel")]
        [SerializeField] private GameObject registerPanel;
        [SerializeField] private InputField regEmail;
        [SerializeField] private InputField regPassword;
        [SerializeField] private InputField regPasswordConfirm;
        [SerializeField] private InputField regDisplayName;
        [SerializeField] private Button registerButton;
        [SerializeField] private Button backToLoginButton;
        [SerializeField] private Text registerStatus;

        private void Start()
        {
            loginButton.onClick.AddListener(OnLogin);
            showRegisterButton.onClick.AddListener(ShowRegister);
            registerButton.onClick.AddListener(OnRegister);
            backToLoginButton.onClick.AddListener(ShowLogin);

            var auth = ClientAuthService.Instance;
            if (auth != null)
            {
                auth.OnLoginSuccess += OnLoginSuccess;
                auth.OnLoginFailed += ShowAuthError;
                auth.OnRegisterSuccess += OnRegisterSuccess;
                auth.OnRegisterFailed += ShowAuthError;
            }

            ShowLogin();
        }

        private void OnDestroy()
        {
            var auth = ClientAuthService.Instance;
            if (auth != null)
            {
                auth.OnLoginSuccess -= OnLoginSuccess;
                auth.OnLoginFailed -= ShowAuthError;
                auth.OnRegisterSuccess -= OnRegisterSuccess;
                auth.OnRegisterFailed -= ShowAuthError;
            }
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Tab))
            {
                if (loginPanel.activeSelf)
                    TabBetween(loginEmail, loginPassword);
                else if (registerPanel.activeSelf)
                    TabBetween(regEmail, regPassword, regPasswordConfirm, regDisplayName);
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Return) || UnityEngine.Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                if (loginPanel.activeSelf)
                    OnLogin();
                else if (registerPanel.activeSelf)
                    OnRegister();
            }
        }

        private static void TabBetween(params InputField[] fields)
        {
            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i].isFocused)
                {
                    var next = fields[(i + 1) % fields.Length];
                    next.ActivateInputField();
                    next.Select();
                    return;
                }
            }
            fields[0].ActivateInputField();
            fields[0].Select();
        }

        // ── Login ─────────────────────────────────────────────────

        private void OnLogin()
        {
            if (string.IsNullOrWhiteSpace(loginEmail.text) || !loginEmail.text.Contains("@"))
            {
                loginStatus.text = "Enter a valid email address.";
                return;
            }
            if (string.IsNullOrWhiteSpace(loginPassword.text))
            {
                loginStatus.text = "Enter your password.";
                return;
            }

            loginStatus.text = "Authenticating...";
            loginButton.interactable = false;

            ClientAuthService.Instance?.Login(loginEmail.text.Trim(), loginPassword.text);
        }

        private void OnLoginSuccess(string message)
        {
            loginStatus.text = "Login successful!";
            loginButton.interactable = true;
            // ClientStateManager handles transition to ServerSelect via event subscription
        }

        // ── Register ──────────────────────────────────────────────

        private void OnRegister()
        {
            if (string.IsNullOrWhiteSpace(regEmail.text) || !regEmail.text.Contains("@"))
            {
                registerStatus.text = "Valid email required.";
                return;
            }
            if (string.IsNullOrWhiteSpace(regPassword.text) || regPassword.text.Length < 6)
            {
                registerStatus.text = "Password must be at least 6 characters.";
                return;
            }
            if (regPassword.text != regPasswordConfirm.text)
            {
                registerStatus.text = "Passwords do not match.";
                return;
            }
            if (string.IsNullOrWhiteSpace(regDisplayName.text) || regDisplayName.text.Trim().Length < 3)
            {
                registerStatus.text = "Display name must be at least 3 characters.";
                return;
            }

            registerStatus.text = "Creating account...";
            registerButton.interactable = false;

            ClientAuthService.Instance?.Register(
                regEmail.text.Trim(), regPassword.text,
                regDisplayName.text.Trim(), regDisplayName.text.Trim(), "");
        }

        private void OnRegisterSuccess(string message)
        {
            registerStatus.text = "Account created!";
            registerButton.interactable = true;
            // ClientStateManager handles transition to ServerSelect via event subscription
        }

        // ── Shared ──────────────────────────────────────────────

        private void ShowLogin()
        {
            loginPanel.SetActive(true);
            registerPanel.SetActive(false);
        }

        private void ShowRegister()
        {
            loginPanel.SetActive(false);
            registerPanel.SetActive(true);
            registerStatus.text = "";
        }

        private void ShowAuthError(string message)
        {
            loginStatus.text = message;
            registerStatus.text = message;
            loginButton.interactable = true;
            registerButton.interactable = true;
        }
    }
}
