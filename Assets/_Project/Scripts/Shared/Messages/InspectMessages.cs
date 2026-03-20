using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    public struct InspectRequestMessage : NetworkMessage
    {
        public uint targetNetId;
    }

    public struct InspectResponseMessage : NetworkMessage
    {
        public string playerName;
        public int level;
        public ClassType classType;
        public RaceType race;
        public int[] equippedItemIds; // 22 slots
    }
}
