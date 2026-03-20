using System.Collections.Generic;
using Empire2.Client;
using Empire2.Client.Services;
using Empire2.Shared.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI
{
    /// <summary>
    /// Server Select screen. Queries game_servers table via ServerListService,
    /// displays server list, handles selection and connection to chosen game world.
    /// No Mirror dependency — connection happens via ClientAuthService.Connect().
    /// </summary>
    public class ServerSelectUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private Transform serverListParent;
        [SerializeField] private GameObject serverEntryPrefab;
        [SerializeField] private Text statusText;
        [SerializeField] private Button refreshButton;

        private List<GameServerInfo> servers;
        private string jwt;

        private void Start()
        {
            if (refreshButton != null)
                refreshButton.onClick.AddListener(RefreshList);

            // Get JWT from ClientAuthService
            jwt = GetJwtFromAuthService();

            RefreshList();
        }

        private void RefreshList()
        {
            statusText.text = "Loading servers...";
            ClearList();

            if (string.IsNullOrEmpty(jwt))
            {
                statusText.text = "Not authenticated. Return to login.";
                return;
            }

            ServerListService.Instance?.QueryServers(jwt, OnServersReceived, OnQueryError);
        }

        private void OnServersReceived(List<GameServerInfo> serverList)
        {
            servers = serverList;

            if (servers.Count == 0)
            {
                statusText.text = "No servers available.";
                return;
            }

            statusText.text = $"{servers.Count} server(s) found. Select a server to play.";

            foreach (var server in servers)
            {
                CreateServerEntry(server);
            }
        }

        private void OnQueryError(string error)
        {
            statusText.text = $"Failed to load servers: {error}";
        }

        private void CreateServerEntry(GameServerInfo server)
        {
            if (serverEntryPrefab == null || serverListParent == null) return;

            var entry = Instantiate(serverEntryPrefab, serverListParent);
            entry.SetActive(true);
            var texts = entry.GetComponentsInChildren<Text>();

            // Expected layout: texts[0]=name, texts[1]=status, texts[2]=population, texts[3]=region
            if (texts.Length >= 1) texts[0].text = server.Name;
            if (texts.Length >= 2)
            {
                texts[1].text = server.Status.ToUpper();
                texts[1].color = server.IsOnline ? Color.green : Color.red;
            }
            if (texts.Length >= 3) texts[2].text = $"{server.PopulationLabel} ({server.Population}/{server.MaxPopulation})";
            if (texts.Length >= 4) texts[3].text = server.Region;

            var button = entry.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = server.IsOnline;

                if (server.IsOnline)
                {
                    var captured = server;
                    button.onClick.AddListener(() => OnServerSelected(captured));
                }

                // Gray out offline servers
                if (!server.IsOnline)
                {
                    var colors = button.colors;
                    colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
                    button.colors = colors;
                }
            }
        }

        private void OnServerSelected(GameServerInfo server)
        {
            statusText.text = $"Connecting to {server.Name}...";

            // Set connecting state
            ClientStateManager.Instance?.SetState(ClientState.Connecting);

            // Connect via service — UI never touches Mirror directly
            // ClientStateManager transitions to CharacterSelect when auth succeeds (via EventBus)
            ClientAuthService.Instance?.Connect(server.Host);
        }

        private void ClearList()
        {
            if (serverListParent == null) return;
            foreach (Transform child in serverListParent)
                Destroy(child.gameObject);
        }

        private string GetJwtFromAuthService()
        {
            return ClientAuthService.Instance?.CurrentJwt;
        }
    }
}
