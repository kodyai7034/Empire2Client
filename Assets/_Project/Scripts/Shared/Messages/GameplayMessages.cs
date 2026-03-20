using Mirror;
using Empire2.Shared.Data;
using UnityEngine;

namespace Empire2.Shared.Messages
{
    public struct PlayerInputMessage : NetworkMessage
    {
        public Vector3 moveDirection;
        public bool jump;
    }

    public struct ChatMessage : NetworkMessage
    {
        public string sender;
        public string text;
        public ChatChannel channel;
    }

    public struct SceneReadyMessage : NetworkMessage { }

    // ── Ability Messages (Server → Client sync) ──────────────────

    /// <summary>Server tells client about a cooldown update for one ability slot.</summary>
    public struct CooldownSyncMessage : NetworkMessage
    {
        public int abilityIndex;
        public float remainingTime;
    }

    /// <summary>Server tells client a cast bar should appear/update.</summary>
    public struct CastBarSyncMessage : NetworkMessage
    {
        public string abilityName;
        public float castTime;
        public float elapsed;
    }
}
