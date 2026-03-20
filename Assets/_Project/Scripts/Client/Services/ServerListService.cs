using System;
using System.Collections;
using System.Collections.Generic;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.Networking;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Queries the game_servers Supabase table via HTTPS REST.
    /// No Mirror dependency — pure web call. Returns parsed GameServerInfo list.
    /// </summary>
    public class ServerListService : MonoBehaviour
    {
        public static ServerListService Instance { get; private set; }

        private string supabaseProjectRef;
        private string supabaseAnonKey;

        private const int StaleThresholdSeconds = 60;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            supabaseProjectRef = Environment.GetEnvironmentVariable("SUPABASE_PROJECT_REF") ?? "waphqwttudfgjeeiqrne";
            supabaseAnonKey = Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
                ?? "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6IndhcGhxd3R0dWRmZ2plZWlxcm5lIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzM2MDIyMjgsImV4cCI6MjA4OTE3ODIyOH0.I5E7GEN51d-qjsY5eel29kL33BDy1nvxxWLhyazwnGM";
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        /// <summary>
        /// Query available game servers from Supabase. Requires a valid JWT.
        /// Filters test servers in non-development builds.
        /// Marks stale servers (no heartbeat > 60s) as offline.
        /// </summary>
        public void QueryServers(string jwt, Action<List<GameServerInfo>> onSuccess, Action<string> onError)
        {
            StartCoroutine(QueryServersCoroutine(jwt, onSuccess, onError));
        }

        private IEnumerator QueryServersCoroutine(string jwt,
            Action<List<GameServerInfo>> onSuccess, Action<string> onError)
        {
            var url = $"https://{supabaseProjectRef}.supabase.co/rest/v1/game_servers?order=name&select=*";

            var request = UnityWebRequest.Get(url);
            request.SetRequestHeader("apikey", supabaseAnonKey);
            request.SetRequestHeader("Authorization", $"Bearer {jwt}");
            request.SetRequestHeader("Accept", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"[ServerList] Query failed: {request.error}");
                onError?.Invoke(request.error);
                request.Dispose();
                yield break;
            }

            var json = request.downloadHandler.text;
            request.Dispose();

            var servers = ParseServerList(json);
            Debug.Log($"[ServerList] Got {servers.Count} servers.");
            onSuccess?.Invoke(servers);
        }

        private List<GameServerInfo> ParseServerList(string json)
        {
            var result = new List<GameServerInfo>();
            if (string.IsNullOrEmpty(json) || json[0] != '[') return result;

            // Simple JSON array parser (same pattern as SupabaseDataAccess)
            json = json.Trim();
            if (json == "[]") return result;

            int depth = 0;
            int objStart = -1;
            for (int i = 0; i < json.Length; i++)
            {
                if (json[i] == '{') { if (depth == 0) objStart = i; depth++; }
                if (json[i] == '}')
                {
                    depth--;
                    if (depth == 0 && objStart >= 0)
                    {
                        var obj = json.Substring(objStart, i - objStart + 1);
                        var server = ParseServerObject(obj);
                        if (ShouldInclude(server))
                            result.Add(server);
                        objStart = -1;
                    }
                }
            }

            return result;
        }

        private GameServerInfo ParseServerObject(string obj)
        {
            var info = new GameServerInfo
            {
                Name = JwtValidator.ParseJsonField(obj, "name") ?? "Unknown",
                Host = JwtValidator.ParseJsonField(obj, "host") ?? "",
                Port = ParseInt(JwtValidator.ParseJsonField(obj, "port"), 7777),
                Status = JwtValidator.ParseJsonField(obj, "status") ?? "offline",
                Population = ParseInt(JwtValidator.ParseJsonField(obj, "population"), 0),
                MaxPopulation = ParseInt(JwtValidator.ParseJsonField(obj, "max_population"), 100),
                Region = JwtValidator.ParseJsonField(obj, "region") ?? "",
                IsTest = JwtValidator.ParseJsonField(obj, "is_test") == "true"
            };

            // Check staleness
            var updatedAt = JwtValidator.ParseJsonField(obj, "updated_at");
            if (!string.IsNullOrEmpty(updatedAt) && info.Status == "online")
            {
                if (DateTimeOffset.TryParse(updatedAt, out var timestamp))
                {
                    var age = DateTimeOffset.UtcNow - timestamp;
                    if (age.TotalSeconds > StaleThresholdSeconds)
                        info.Status = "offline";
                }
            }

            return info;
        }

        private bool ShouldInclude(GameServerInfo server)
        {
            #if DEVELOPMENT_BUILD || UNITY_EDITOR
            return true; // Show all servers including test
            #else
            return !server.IsTest;
            #endif
        }

        private static int ParseInt(string s, int defaultValue)
        {
            return int.TryParse(s, out var val) ? val : defaultValue;
        }
    }
}
