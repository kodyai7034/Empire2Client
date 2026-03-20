using System;
using Mirror;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Owns all character-related networking (list, create, delete, select, name check).
    /// UI calls methods, subscribes to events. No UI code should directly touch NetworkClient for characters.
    /// </summary>
    public class ClientCharacterService : MonoBehaviour
    {
        public static ClientCharacterService Instance { get; private set; }

        // ── Events ──────────────────────────────────────────────

        public event Action<CharacterSummary[]> OnCharacterListReceived;
        public event Action<bool, string> OnCharacterCreated;
        public event Action<bool, string> OnCharacterDeleted;
        public event Action<bool, string> OnCharacterSelected;
        public event Action<bool> OnNameCheckResult;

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
            NetworkClient.RegisterHandler<CharacterListResponse>(HandleCharacterList);
            NetworkClient.RegisterHandler<CharacterCreateResponse>(HandleCreateResponse);
            NetworkClient.RegisterHandler<CharacterDeleteResponse>(HandleDeleteResponse);
            NetworkClient.RegisterHandler<CharacterSelectResponse>(HandleSelectResponse);
            NetworkClient.RegisterHandler<NameCheckResponse>(HandleNameCheck);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<CharacterListResponse>();
                NetworkClient.UnregisterHandler<CharacterCreateResponse>();
                NetworkClient.UnregisterHandler<CharacterDeleteResponse>();
                NetworkClient.UnregisterHandler<CharacterSelectResponse>();
                NetworkClient.UnregisterHandler<NameCheckResponse>();
            }
        }

        // ── Public API (called by UI) ───────────────────────────

        public void RequestCharacterList()
        {
            NetworkClient.Send(new CharacterListRequest());
        }

        public void CreateCharacter(CharacterCreateRequest request)
        {
            NetworkClient.Send(request);
        }

        public void DeleteCharacter(int characterId)
        {
            NetworkClient.Send(new CharacterDeleteRequest { characterId = characterId });
        }

        public void SelectCharacter(int characterId)
        {
            NetworkClient.Send(new CharacterSelectRequest { characterId = characterId });
        }

        public void CheckNameAvailable(string name)
        {
            NetworkClient.Send(new NameCheckRequest { name = name });
        }

        // ── Network handlers ────────────────────────────────────

        private void HandleCharacterList(CharacterListResponse msg)
        {
            OnCharacterListReceived?.Invoke(msg.characters);
        }

        private void HandleCreateResponse(CharacterCreateResponse msg)
        {
            OnCharacterCreated?.Invoke(msg.success, msg.message);
        }

        private void HandleDeleteResponse(CharacterDeleteResponse msg)
        {
            OnCharacterDeleted?.Invoke(msg.success, msg.message);
        }

        private void HandleSelectResponse(CharacterSelectResponse msg)
        {
            // Fire event only — no scene transition.
            // Server sends EnterWorldMessage separately, which ClientStateManager handles.
            OnCharacterSelected?.Invoke(msg.success, msg.message);
        }

        private void HandleNameCheck(NameCheckResponse msg)
        {
            OnNameCheckResult?.Invoke(msg.available);
        }
    }
}
