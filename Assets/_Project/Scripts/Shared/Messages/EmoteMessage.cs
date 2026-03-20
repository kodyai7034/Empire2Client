using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    /// <summary>Client → Server: player wants to emote.</summary>
    public struct EmoteRequestMessage : NetworkMessage
    {
        public EmoteType emoteType;
    }

    /// <summary>Server → Clients: a player performed an emote (broadcast to nearby).</summary>
    public struct EmoteBroadcastMessage : NetworkMessage
    {
        public string playerName;
        public EmoteType emoteType;
    }
}
