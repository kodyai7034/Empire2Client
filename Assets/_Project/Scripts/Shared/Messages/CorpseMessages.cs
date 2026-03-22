using Mirror;

namespace Empire2.Shared.Messages
{
    /// <summary>Client → Server: player uses Bind Affinity near a Soulbinder NPC.</summary>
    public struct BindAffinityRequestMessage : NetworkMessage
    {
        public uint soulbinderNetId;
    }

    /// <summary>Server → Client: result of bind affinity attempt.</summary>
    public struct BindAffinityResponseMessage : NetworkMessage
    {
        public bool success;
        public string message;
    }

    /// <summary>Client → Server: request corpse locations (/corpse command).</summary>
    public struct CorpseLocatorRequestMessage : NetworkMessage { }

    /// <summary>Server → Client: response to /corpse command with all active corpse locations.</summary>
    public struct CorpseLocatorResponseMessage : NetworkMessage
    {
        public CorpseLocationInfo[] corpses;
    }

    /// <summary>Location info for a single player corpse.</summary>
    public struct CorpseLocationInfo
    {
        public string zoneName;
        public float posX, posY, posZ;
        public int ageMinutes;
    }
}
