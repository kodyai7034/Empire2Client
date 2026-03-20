using System;
using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [Serializable]
    public struct RecipeIngredient
    {
        public int itemId;
        public int quantity;
    }

    [CreateAssetMenu(fileName = "NewRecipe", menuName = "Empire2/Crafting Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        [Header("Identity")]
        public int recipeId;
        public string recipeName;

        [Header("Tradeskill")]
        public Tradeskill tradeskill;
        public int minimumSkill;

        [Header("Ingredients")]
        public RecipeIngredient[] ingredients;

        [Header("Output")]
        public int outputItemId;
        public int outputQuantity = 1;
    }
}
