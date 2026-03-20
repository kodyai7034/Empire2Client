using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    public struct CharacterListRequest : NetworkMessage { }

    public struct CharacterListResponse : NetworkMessage
    {
        public CharacterSummary[] characters;
    }

    [System.Serializable]
    public struct CharacterSummary
    {
        public int id;
        public string name;
        public RaceType race;
        public ClassType classType;
        public int level;
    }

    public struct CharacterCreateRequest : NetworkMessage
    {
        public string name;
        public RaceType race;
        public ClassType classType;
        public CharacterStats allocatedStats;
    }

    public struct CharacterCreateResponse : NetworkMessage
    {
        public bool success;
        public string message;
    }

    public struct CharacterDeleteRequest : NetworkMessage
    {
        public int characterId;
    }

    public struct CharacterDeleteResponse : NetworkMessage
    {
        public bool success;
        public string message;
    }

    public struct CharacterSelectRequest : NetworkMessage
    {
        public int characterId;
    }

    public struct CharacterSelectResponse : NetworkMessage
    {
        public bool success;
        public string message;
    }

    public struct NameCheckRequest : NetworkMessage
    {
        public string name;
    }

    public struct NameCheckResponse : NetworkMessage
    {
        public bool available;
    }
}
