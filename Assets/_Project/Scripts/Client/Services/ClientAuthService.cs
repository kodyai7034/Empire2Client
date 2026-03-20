using System;
using System.Text;
using Mirror;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.Networking;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side auth service. Authenticates with Supabase Auth over HTTPS,
    /// receives a JWT, then sends the JWT to the game server via Mirror.
    /// The game server never sees passwords — only JWT tokens.
    /// </summary>
    public class ClientAuthService : MonoBehaviour
    {
        public static ClientAuthService Instance { get; private set; }

        public event Action<string> OnLoginSuccess;
        public event Action<string> OnLoginFailed;
        public event Action<string> OnRegisterSuccess;
        public event Action<string> OnRegisterFailed;
        public event Action<string> OnConnected;

        public bool IsConnected { get; private set; }

        // JWT from Supabase Auth — sent to game server, never stored permanently
        private string currentJwt;

        /// <summary>The current JWT token from Supabase Auth. Null if not authenticated.</summary>
        public string CurrentJwt => currentJwt;

        // Supabase config — loaded from env vars
        private string supabaseProjectRef;
        private string supabaseAnonKey;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            supabaseProjectRef = Environment.GetEnvironmentVariable("SUPABASE_PROJECT_REF") ?? "waphqwttudfgjeeiqrne";
            supabaseAnonKey = Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
                ?? "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6IndhcGhxd3R0dWRmZ2plZWlxcm5lIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzM2MDIyMjgsImV4cCI6MjA4OTE3ODIyOH0.I5E7GEN51d-qjsY5eel29kL33BDy1nvxxWLhyazwnGM";

            EventBus.Subscribe<AuthSucceededEvent>(OnAuthSucceeded);
            EventBus.Subscribe<AuthFailedEvent>(OnAuthFailed);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<AuthSucceededEvent>(OnAuthSucceeded);
            EventBus.Unsubscribe<AuthFailedEvent>(OnAuthFailed);
            if (Instance == this)
                Instance = null;
        }

        // ── Connection ──────────────────────────────────────────

        /// <summary>Connect to game server and send JWT for validation.</summary>
        public void Connect(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                address = "localhost";

            var nm = NetworkManager.singleton;
            if (nm == null)
            {
                Debug.LogError("[ClientAuth] NetworkManager.singleton is null!");
                return;
            }

            nm.networkAddress = address;
            Debug.Log($"[ClientAuth] Connecting to {address}, transport: {nm.transport?.GetType().Name ?? "NULL"}");

            // Set pending token for the authenticator to send on connect
            Empire2.Shared.Utility.AuthTokenBridge.PendingToken = currentJwt;

#if UNITY_EDITOR
            // Host mode only in editor for local testing
            if (address == "localhost" || address == "127.0.0.1")
                nm.StartHost();
            else
#endif
                nm.StartClient();

            Debug.Log($"[ClientAuth] StartClient() called. NetworkClient.active={NetworkClient.active}");
            IsConnected = true;
            OnConnected?.Invoke(address);

            // Send JWT to game server after connection is established
            // The AuthRequestMessage is sent when Mirror calls OnClientAuthenticate
            // on the authenticator, which triggers the auth flow
        }

        /// <summary>Called by the authenticator's client-side auth flow to get the token to send.</summary>
        public void SendAuthToken()
        {
            if (!string.IsNullOrEmpty(currentJwt))
            {
                NetworkClient.Send(new AuthRequestMessage { token = currentJwt });
            }
            else
            {
                Debug.LogWarning("[ClientAuth] No JWT available. Login first.");
            }
        }

        // ── Login via Supabase HTTPS ────────────────────────────

        /// <summary>
        /// Authenticate with Supabase Auth over HTTPS. On success, stores JWT and fires OnLoginSuccess.
        /// Call Connect() after this to send the JWT to the game server.
        /// </summary>
        public void Login(string email, string password)
        {
            StartCoroutine(LoginCoroutine(email, password));
        }

        private System.Collections.IEnumerator LoginCoroutine(string email, string password)
        {
            var url = $"https://{supabaseProjectRef}.supabase.co/auth/v1/token?grant_type=password";
            var body = $"{{\"email\":\"{JsonHelper.EscapeJson(email)}\",\"password\":\"{JsonHelper.EscapeJson(password)}\"}}";

            var request = new UnityWebRequest(url, "POST");
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("apikey", supabaseAnonKey);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                var errorMsg = ParseErrorMessage(request.downloadHandler?.text) ?? request.error;
                Debug.LogWarning($"[ClientAuth] Login failed: {errorMsg}");
                OnLoginFailed?.Invoke(errorMsg);
            }
            else
            {
                var responseJson = request.downloadHandler.text;
                currentJwt = JwtValidator.ParseJsonField(responseJson, "access_token");

                if (!string.IsNullOrEmpty(currentJwt))
                {
                    Debug.Log("[ClientAuth] Login successful — JWT received.");
                    OnLoginSuccess?.Invoke("Login successful.");
                }
                else
                {
                    OnLoginFailed?.Invoke("Login succeeded but no token returned.");
                }
            }

            request.Dispose();
        }

        // ── Register via Supabase HTTPS ─────────────────────────

        /// <summary>
        /// Register a new account with Supabase Auth over HTTPS.
        /// On success, stores JWT and fires OnRegisterSuccess.
        /// </summary>
        public void Register(string email, string password, string username, string firstName, string lastName)
        {
            StartCoroutine(RegisterCoroutine(email, password, username, firstName, lastName));
        }

        private System.Collections.IEnumerator RegisterCoroutine(string email, string password,
            string username, string firstName, string lastName)
        {
            var url = $"https://{supabaseProjectRef}.supabase.co/auth/v1/signup";
            var body = $"{{\"email\":\"{JsonHelper.EscapeJson(email)}\",\"password\":\"{JsonHelper.EscapeJson(password)}\"," +
                       $"\"data\":{{\"username\":\"{JsonHelper.EscapeJson(username)}\",\"first_name\":\"{JsonHelper.EscapeJson(firstName)}\",\"last_name\":\"{JsonHelper.EscapeJson(lastName)}\"}}}}";

            var request = new UnityWebRequest(url, "POST");
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("apikey", supabaseAnonKey);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                var errorMsg = ParseErrorMessage(request.downloadHandler?.text) ?? request.error;
                Debug.LogWarning($"[ClientAuth] Registration failed: {errorMsg}");
                OnRegisterFailed?.Invoke(errorMsg);
            }
            else
            {
                var responseJson = request.downloadHandler.text;
                currentJwt = JwtValidator.ParseJsonField(responseJson, "access_token");

                if (!string.IsNullOrEmpty(currentJwt))
                {
                    Debug.Log("[ClientAuth] Registration successful — JWT received.");
                    OnRegisterSuccess?.Invoke("Account created!");
                }
                else
                {
                    OnRegisterFailed?.Invoke("Registration succeeded but no token returned.");
                }
            }

            request.Dispose();
        }

        // ── Callbacks from ServerAuthenticator (via EventBus) ──

        private void OnAuthSucceeded(AuthSucceededEvent evt)
        {
            OnLoginSuccess?.Invoke(evt.Message);
        }

        private void OnAuthFailed(AuthFailedEvent evt)
        {
            OnLoginFailed?.Invoke(evt.Message);
        }

        // ── Helpers ─────────────────────────────────────────────

        private static string ParseErrorMessage(string responseBody)
        {
            if (string.IsNullOrEmpty(responseBody)) return null;
            // Supabase errors have {"error":"...", "error_description":"...", "msg":"..."}
            var msg = JwtValidator.ParseJsonField(responseBody, "error_description");
            if (!string.IsNullOrEmpty(msg)) return msg;
            msg = JwtValidator.ParseJsonField(responseBody, "msg");
            if (!string.IsNullOrEmpty(msg)) return msg;
            msg = JwtValidator.ParseJsonField(responseBody, "error");
            return msg;
        }
    }
}
