using System;

namespace Empire2.Shared.Data
{
    /// <summary>Shared group constants. Used by both server (GroupManager) and client (GroupPanel).</summary>
    public static class GroupConstants
    {
        public const int MaxGroupSize = 6;
    }

    [Serializable]
    public struct GroupMemberData
    {
        public uint NetId;
        public string Name;
        public int Level;
        public ClassType ClassType;
        public int CurrentHP;
        public int MaxHP;
        public int CurrentMana;
        public int MaxMana;
        public GroupRole Role;
    }
}
