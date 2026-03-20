using Mirror;
using Empire2.Shared.Data;

namespace Empire2.Shared.Messages
{
    public struct CraftingRecipeInfo
    {
        public int recipeId;
        public string recipeName;
        public int minimumSkill;
        public int outputItemId;
        public int outputQuantity;
        public bool canAttempt;
        public float successChance;
    }

    public struct CraftingStationOpenMessage : NetworkMessage
    {
        public uint stationNetId;
        public Tradeskill tradeskill;
        public int playerSkill;
        public CraftingRecipeInfo[] recipes;
    }

    public struct CraftingResultMessage : NetworkMessage
    {
        public bool success;
        public string message;
        public int newSkillLevel;
    }
}
