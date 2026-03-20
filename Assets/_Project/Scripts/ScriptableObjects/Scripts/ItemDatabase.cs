using UnityEngine;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Empire2/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        public ItemDefinition[] items;

        public ItemDefinition GetItem(int id)
        {
            if (items == null || id < 0 || id >= items.Length)
                return null;
            return items[id];
        }

        public int Count => items != null ? items.Length : 0;
    }
}
