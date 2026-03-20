using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    public struct WhoRequestMessage : NetworkMessage { }

    public struct WhoResponseMessage : NetworkMessage
    {
        public WhoEntry[] players;
    }

    public struct WhoEntry
    {
        public string name;
        public int level;
        public ClassType classType;
        public int zoneId;
    }
}
