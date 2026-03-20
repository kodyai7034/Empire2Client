using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    /// <summary>Full group roster — sent on join, leave, kick, promote.</summary>
    public struct GroupRosterMessage : NetworkMessage
    {
        public int groupId;
        public GroupMemberData[] members;
    }

    /// <summary>Invite prompt sent to target player.</summary>
    public struct GroupInviteMessage : NetworkMessage
    {
        public string inviterName;
        public uint inviterNetId;
        public float timeoutSeconds;
    }

    /// <summary>Sent to members when group is disbanded, or to a kicked player.</summary>
    public struct GroupDisbandedMessage : NetworkMessage { }

    /// <summary>Periodic HP/mana update for group member frames (every 0.5s).</summary>
    public struct GroupMemberUpdateMessage : NetworkMessage
    {
        public GroupMemberData[] members;
    }

    /// <summary>Generic result for group commands (invite, kick, etc.).</summary>
    public struct GroupActionResultMessage : NetworkMessage
    {
        public bool success;
        public string message;
    }
}
