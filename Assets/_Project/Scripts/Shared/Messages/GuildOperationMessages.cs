using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    // ── Client → Server ──────────────────────────────────────

    public struct GuildCreateRequest : NetworkMessage
    {
        public string guildName;
    }

    public struct GuildInviteRequest : NetworkMessage
    {
        public uint targetNetId;
    }

    public struct GuildInviteResponseMsg : NetworkMessage
    {
        public bool accepted;
    }

    public struct GuildKickRequest : NetworkMessage
    {
        public string characterName;
    }

    public struct GuildPromoteRequest : NetworkMessage
    {
        public string characterName;
    }

    public struct GuildDemoteRequest : NetworkMessage
    {
        public string characterName;
    }

    public struct GuildTransferRequest : NetworkMessage
    {
        public string characterName;
    }

    public struct GuildDisbandRequest : NetworkMessage { }

    public struct GuildSetMotdRequest : NetworkMessage
    {
        public string motd;
    }

    public struct GuildLeaveRequest : NetworkMessage { }

    // ── Server → Client ──────────────────────────────────────

    public struct GuildInfoMessage : NetworkMessage
    {
        public string guildName;
        public string motd;
        public GuildRosterEntry[] members;
    }

    public struct GuildRosterEntry
    {
        public string characterName;
        public GuildRank rank;
        public bool isOnline;
    }

    public struct GuildResultMessage : NetworkMessage
    {
        public bool success;
        public string message;
    }

    public struct GuildInviteReceivedMessage : NetworkMessage
    {
        public string inviterName;
        public string guildName;
    }
}
