using System.Collections;
using Empire2.Client.Services;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Empire2.Client
{
    /// <summary>
    /// Manages the client-side state machine for pre-game flow.
    /// Replaces SceneFlowManager. Toggles UI panels instead of loading/unloading scenes.
    /// The only real scene transition is Loading → InWorld (World scene loaded additively).
    /// Server drives this transition via EnterWorldMessage.
    /// </summary>
    public class ClientStateManager : MonoBehaviour
    {
        public static ClientStateManager Instance { get; private set; }

        [Header("Panels")]
        [SerializeField] private GameObject loginPanel;
        [SerializeField] private GameObject serverSelectPanel;
        [SerializeField] private GameObject characterSelectPanel;
        [SerializeField] private GameObject characterCreatePanel;
        [SerializeField] private GameObject loadingPanel;

        [Header("Offline Scene Objects")]
        [SerializeField] private Camera offlineCamera;
        [SerializeField] private Canvas offlineCanvas;

        public ClientState CurrentState { get; private set; }

        private bool worldLoaded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            // Subscribe to service events
            var auth = ClientAuthService.Instance;
            if (auth != null)
            {
                auth.OnLoginSuccess += _ => SetState(ClientState.ServerSelect);
                auth.OnRegisterSuccess += _ => SetState(ClientState.ServerSelect);
            }

            // Auth acceptance/failure via EventBus (multiple subscribers supported)
            EventBus.Subscribe<AuthSucceededEvent>(OnAuthSucceeded);
            EventBus.Subscribe<AuthFailedEvent>(OnAuthFailed);

            // Register Mirror handler for EnterWorldMessage
            NetworkClient.RegisterHandler<EnterWorldMessage>(OnEnterWorldMessage);

            SetState(ClientState.Login);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<AuthSucceededEvent>(OnAuthSucceeded);
            EventBus.Unsubscribe<AuthFailedEvent>(OnAuthFailed);
            if (Instance == this)
                Instance = null;
        }

        private void OnAuthSucceeded(AuthSucceededEvent evt)
        {
            SetState(ClientState.CharacterSelect);
        }

        private void OnAuthFailed(AuthFailedEvent evt)
        {
            Debug.LogWarning($"[ClientState] Auth failed: {evt.Message}");
            SetState(ClientState.ServerSelect);
        }

        // ── State Management ────────────────────────────────────

        public void SetState(ClientState newState)
        {
            CurrentState = newState;

            // Hide all panels
            SetPanel(loginPanel, false);
            SetPanel(serverSelectPanel, false);
            SetPanel(characterSelectPanel, false);
            SetPanel(characterCreatePanel, false);
            SetPanel(loadingPanel, false);

            // Show the correct panel
            switch (newState)
            {
                case ClientState.Login:
                    SetPanel(loginPanel, true);
                    EnableOffline(true);
                    break;
                case ClientState.ServerSelect:
                    SetPanel(serverSelectPanel, true);
                    break;
                case ClientState.Connecting:
                    SetPanel(loadingPanel, true);
                    break;
                case ClientState.CharacterSelect:
                    SetPanel(characterSelectPanel, true);
                    break;
                case ClientState.CharacterCreate:
                    SetPanel(characterCreatePanel, true);
                    break;
                case ClientState.Loading:
                    SetPanel(loadingPanel, true);
                    break;
                case ClientState.InWorld:
                    EnableOffline(false);
                    break;
            }

            Debug.Log($"[ClientState] → {newState}");
        }

        // ── World Scene Loading ─────────────────────────────────

        private void OnEnterWorldMessage(EnterWorldMessage msg)
        {
            Debug.Log("[ClientState] Received EnterWorldMessage from server.");
            StartCoroutine(LoadWorldScene());
        }

        private IEnumerator LoadWorldScene()
        {
            SetState(ClientState.Loading);

            var op = SceneManager.LoadSceneAsync("World", LoadSceneMode.Additive);
            if (op == null)
            {
                Debug.LogError("[ClientState] Failed to start loading World scene.");
                SetState(ClientState.CharacterSelect);
                yield break;
            }

            while (!op.isDone)
                yield return null;

            // Set World as active scene (lighting, new objects spawn here)
            var worldScene = SceneManager.GetSceneByName("World");
            if (worldScene.IsValid())
                SceneManager.SetActiveScene(worldScene);

            worldLoaded = true;

            // Hide Offline scene visuals
            EnableOffline(false);

            // Tell Mirror we're ready — this triggers SpawnObserversForConnection
            // which sends spawn messages for all existing entities (mobs)
            NetworkClient.Ready();

            // Tell the server we're ready for player spawn
            NetworkClient.Send(new SceneReadyMessage());

            // Create gameplay UI (HUD, Chat, Target) — follows the player, not the scene
            GameplayUIManager.Instance?.CreateGameplayUI();

            SetState(ClientState.InWorld);
            Debug.Log("[ClientState] World loaded. Client ready. Entering game.");
        }

        // ── Disconnect / Return to Offline ──────────────────────

        public void ReturnToOffline()
        {
            Debug.Log("[ClientState] Returning to Offline.");

            if (worldLoaded)
            {
                var worldScene = SceneManager.GetSceneByName("World");
                if (worldScene.IsValid() && worldScene.isLoaded)
                    SceneManager.UnloadSceneAsync(worldScene);
                worldLoaded = false;
            }

            // Destroy gameplay UI
            GameplayUIManager.Instance?.DestroyGameplayUI();

            EnableOffline(true);
            SetState(ClientState.Login);
        }

        // ── Helpers ─────────────────────────────────────────────

        private static void SetPanel(GameObject panel, bool active)
        {
            if (panel != null)
                panel.SetActive(active);
        }

        private void EnableOffline(bool enabled)
        {
            if (offlineCamera != null)
                offlineCamera.enabled = enabled;
            if (offlineCanvas != null)
                offlineCanvas.enabled = enabled;
        }
    }
}
