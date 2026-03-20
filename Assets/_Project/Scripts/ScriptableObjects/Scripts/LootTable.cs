using UnityEngine;
using Empire2.Shared.Data;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewLootTable", menuName = "Empire2/Loot Table")]
    public class LootTable : ScriptableObject
    {
        public LootTableEntry[] entries;
    }
}
